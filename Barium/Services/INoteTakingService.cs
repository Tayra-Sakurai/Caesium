// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Barium.Services
{
    public interface INoteTakingService
    {
        /// <summary>
        /// Takes notes about the lecture based on the transcription.
        /// </summary>
        /// <param name="transcription">The transcription of the lecture.</param>
        /// <returns>The asynchronous task instance.</returns>
        Task<string> TakeNotesAsync(string transcription);

        /// <summary>
        /// Generates questions from the supplied notes.
        /// </summary>
        /// <param name="notes">The notes used to generate questions.</param>
        /// <returns>A task that represents the asynchronous question-generation operation.</returns>
        Task<IList<string>> GenerateQuestionsAsync(string notes);

        /// <summary>
        /// The subject name to be used.
        /// </summary>
        string SubjectName { get; set; }
    }
}
