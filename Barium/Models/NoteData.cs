// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Barium.Models
{
    [Description("The object which represents the note.")]
    public class NoteData
    {
        [Description("The subject name.")]
        public string? Subject { get; set; }

        [Description("The markdown formatted notes of the lecture.")]
        public string? Note { get; set; }
    }
}
