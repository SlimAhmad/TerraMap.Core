// ---------------------------------------------------------------
// Copyright (c) 2026 Ahmad Salim
// Licensed under the MIT License.
// ---------------------------------------------------------------

namespace TerraMap.Abstractions.VoiceInstructions
{
    /// <summary>
    /// Represents words to speak to a traveller.
    /// </summary>
    public class VoiceInstruction
    {
        /// <summary>
        /// Gets or sets the words.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Gets or sets the language of the words, for example "en", or null for the provider's
        /// default.
        /// </summary>
        public string Language { get; set; }
    }
}
