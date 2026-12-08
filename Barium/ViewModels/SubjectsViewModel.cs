// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Barium.Contexts;
using Barium.Messages;
using Barium.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Barium.ViewModels
{
    public partial class SubjectsViewModel : ObservableObject
    {
        private IDbContextFactory<BariumContext> factory;

        public SubjectsViewModel(IDbContextFactory<BariumContext> factory)
        {
            this.factory = factory;
            Subjects = [];
        }

        public ObservableCollection<Subject> Subjects { get; }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(InvokeCommand))]
        public partial Subject? Subject { get; set; }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            using BariumContext context = await factory.CreateDbContextAsync();

            Subjects.Clear();

            await foreach (
                Subject subject in
                context.Subjects
                .AsNoTracking()
                .AsAsyncEnumerable())
                Subjects.Add(subject);

            Subject = null;
        }

        private bool CanInvoke()
        {
            return Subject is not null;
        }

        [RelayCommand(CanExecute = nameof(CanInvoke))]
        private void Invoke()
        {
            if (Subject is null)
                return;

            WeakReferenceMessenger.Default.Send(new SubjectInvokedMessage(Subject));
        }

        [RelayCommand]
        private void Add()
        {
            Subject subject = new();
            WeakReferenceMessenger.Default.Send(new SubjectInvokedMessage(subject));
        }
    }
}
