// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Android.App;
using Android.Content;
using Android.Media;
using Android.Speech.Tts;
using TerraMap.Abstractions.VoiceInstructions;

namespace TerraMap.Samples.Maui.Brokers.Voices
{
    /// <summary>
    /// Speaks the instructions with the voice of the phone. The phone writes the whole sentence to a
    /// file before the sound starts, because a voice that is still being made while it plays can
    /// crackle when the phone is busy with the map.
    /// </summary>
    public class PhoneVoiceBroker : IVoiceProvider
    {
        private readonly SemaphoreSlim voiceSemaphore = new SemaphoreSlim(initialCount: 1, maxCount: 1);
        private readonly AudioAttributes audioAttributes;
        private readonly AudioManager audioManager;
        private TextToSpeech textToSpeech;
        private SpeechListener speechListener;

        // Without this reference, the garbage collector can remove the player while it still plays.
        private MediaPlayer mediaPlayer;

        private int lastNumber;

        public PhoneVoiceBroker()
        {
            this.audioManager = (AudioManager)Application.Context.GetSystemService(Context.AudioService);

            this.audioAttributes = new AudioAttributes.Builder()
                .SetUsage(AudioUsageKind.AssistanceNavigationGuidance)
                    .SetContentType(AudioContentType.Speech)
                        .Build();
        }

        public string Name => "Phone";

        /// <summary>
        /// Starts to speak, and doesn't wait for the end, because the trip goes on in the meantime.
        /// </summary>
        public ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default)
        {
            _ = Task.Run(() => SpeakAsync(voiceInstruction.Text), CancellationToken.None);

            return ValueTask.FromResult(voiceInstruction);
        }

        private async Task SpeakAsync(string text)
        {
            int number = Interlocked.Increment(ref this.lastNumber);
            await this.voiceSemaphore.WaitAsync();

            try
            {
                // An instruction that waited while a newer one arrived is out of date.
                if (number == Volatile.Read(ref this.lastNumber))
                {
                    await PlayAsync(await CreateSpeechFileAsync(text));
                }
            }
            catch (Exception exception)
            {
                Trace.TraceWarning($"The phone can't speak: {exception.Message}");
            }
            finally
            {
                this.voiceSemaphore.Release();
            }
        }

        private async Task<string> CreateSpeechFileAsync(string text)
        {
            if (this.textToSpeech is null)
            {
                var newSpeechListener = new SpeechListener();
                var newTextToSpeech = new TextToSpeech(Application.Context, newSpeechListener);
                await newSpeechListener.StartTask;
                newTextToSpeech.SetOnUtteranceProgressListener(newSpeechListener.ProgressListener);
                this.speechListener = newSpeechListener;
                this.textToSpeech = newTextToSpeech;
            }

            string filePath = Path.Combine(Application.Context.CacheDir.AbsolutePath, "instruction.wav");
            Task speechTask = this.speechListener.ProgressListener.WaitForSpeechAsync();

            OperationResult operationResult = this.textToSpeech.SynthesizeToFile(
                text,
                @params: null,
                new Java.IO.File(filePath),
                utteranceId: "instruction");

            if (operationResult is not OperationResult.Success)
            {
                throw new InvalidOperationException("The voice didn't accept the text.");
            }

            await speechTask;

            return filePath;
        }

        // Music gets quieter while the instruction plays.
        private async Task PlayAsync(string filePath)
        {
            var completionSource = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            this.mediaPlayer = new MediaPlayer();
            AudioFocusRequestClass audioFocusRequest = null;

            try
            {
                this.mediaPlayer.SetAudioAttributes(this.audioAttributes);
                this.mediaPlayer.Completion += (_, _) => completionSource.TrySetResult();

                this.mediaPlayer.Error += (_, eventArgs) => completionSource.TrySetException(
                    new InvalidOperationException($"Playing failed: {eventArgs.What}"));

                await this.mediaPlayer.SetDataSourceAsync(filePath);
                this.mediaPlayer.Prepare();
                audioFocusRequest = RequestAudioFocus();
                this.mediaPlayer.Start();
                await completionSource.Task;
            }
            finally
            {
                this.mediaPlayer.Release();
                this.mediaPlayer.Dispose();
                this.mediaPlayer = null;
                AbandonAudioFocus(audioFocusRequest);
            }
        }

        private AudioFocusRequestClass RequestAudioFocus()
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(26) is false)
            {
                return null;
            }

            AudioFocusRequestClass audioFocusRequest =
                new AudioFocusRequestClass.Builder(AudioFocus.GainTransientMayDuck)
                    .SetAudioAttributes(this.audioAttributes)
                        .Build();

            this.audioManager.RequestAudioFocus(audioFocusRequest);

            return audioFocusRequest;
        }

        private void AbandonAudioFocus(AudioFocusRequestClass audioFocusRequest)
        {
            if (OperatingSystem.IsAndroidVersionAtLeast(26) && audioFocusRequest is not null)
            {
                this.audioManager.AbandonAudioFocusRequest(audioFocusRequest);
            }
        }

        private sealed class SpeechListener : Java.Lang.Object, TextToSpeech.IOnInitListener
        {
            private readonly TaskCompletionSource startCompletionSource =
                new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            public Task StartTask => this.startCompletionSource.Task;
            public SpeechProgressListener ProgressListener { get; } = new SpeechProgressListener();

            public void OnInit(OperationResult status)
            {
                if (status is OperationResult.Success)
                {
                    this.startCompletionSource.TrySetResult();
                }
                else
                {
                    this.startCompletionSource.TrySetException(
                        new InvalidOperationException("The phone has no voice."));
                }
            }
        }

        private sealed class SpeechProgressListener : UtteranceProgressListener
        {
            private TaskCompletionSource speechCompletionSource;

            public Task WaitForSpeechAsync()
            {
                this.speechCompletionSource =
                    new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

                return this.speechCompletionSource.Task;
            }

            public override void OnStart(string utteranceId)
            { }

            public override void OnDone(string utteranceId) =>
                this.speechCompletionSource?.TrySetResult();

            [Obsolete("Android still calls it.")]
            public override void OnError(string utteranceId) =>
                this.speechCompletionSource?.TrySetException(
                    new InvalidOperationException("The voice failed."));
        }
    }
}
