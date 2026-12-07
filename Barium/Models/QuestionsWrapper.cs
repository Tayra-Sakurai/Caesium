// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Barium.Models
{
    [Description("The wrapper class for question generation output.")]
    public class QuestionsWrapper
    {
        [Description("The questions recommended to be asked.")]
        public List<string> Questions { get; set; } = [];
    }
}
