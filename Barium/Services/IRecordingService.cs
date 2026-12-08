// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Barium.Services
{
    public interface IRecordingService
    {
        /// <summary>
        /// Transcribes the audio from microphone.
        /// </summary>
        /// <returns>The transcription.</returns>
        Task<string> TranscribeAsync();

        /// <summary>
        /// Starts to record the audio from microphone.
        /// </summary>
        /// <returns>The task which represents the asynchronous action.</returns>
        Task StartRecordingAsync();

        /// <summary>
        /// Represents whether the interface is recording audio data.
        /// </summary>
        bool Recording { get; set; }
    }
}
