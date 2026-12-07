// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Barium.Models;
using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Barium.Messages
{
    public class SubjectUpdatedMessage : ValueChangedMessage<Subject>
    {
        public SubjectUpdatedMessage(Subject value) : base(value) { }
    }
}
