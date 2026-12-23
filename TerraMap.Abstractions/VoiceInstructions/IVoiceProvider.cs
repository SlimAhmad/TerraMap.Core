// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

using System.Threading;
using System.Threading.Tasks;

namespace TerraMap.Abstractions.VoiceInstructions
{
    /// <summary>
    /// Defines a way to speak to a traveller.
    /// </summary>
    /// <remarks>
    /// Exceptions thrown by implementations are expected to implement one of the marker
    /// interfaces that the method lists.
    /// </remarks>
    public interface IVoiceProvider
    {
        /// <summary>
        /// Gets the unique name of the provider.
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Speaks an instruction. It should return once the words are queued, because the trip
        /// waits for it.
        /// </summary>
        /// <param name="voiceInstruction">The words to speak.</param>
        /// <param name="cancellationToken">
        /// A token that can be used to cancel the asynchronous operation.
        /// </param>
        /// <returns>The instruction that is spoken.</returns>
        /// <exception cref="Exceptions.IVoiceProviderValidationException">
        /// Thrown when the provider rejects the words or the language.
        /// </exception>
        /// <exception cref="Exceptions.IVoiceProviderDependencyException">
        /// Thrown when the speech engine fails.
        /// </exception>
        /// <exception cref="Exceptions.IVoiceProviderServiceException">
        /// Thrown when an unexpected fault occurs in the provider itself.
        /// </exception>
        ValueTask<VoiceInstruction> SpeakVoiceInstructionAsync(
            VoiceInstruction voiceInstruction,
            CancellationToken cancellationToken = default);
    }
}
