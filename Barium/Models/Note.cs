// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.Text;

namespace Barium.Models
{
    public class Note
    {
        public int Id { get; set; }
        public string Notes { get; set; } = string.Empty;
        public string? FilePath { get; set; }
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
    }
}
