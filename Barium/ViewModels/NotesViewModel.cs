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
    public partial class NotesViewModel : ObservableObject
    {
        private IDbContextFactory<BariumContext> factory;

        public NotesViewModel(IDbContextFactory<BariumContext> factory)
        {
            this.factory = factory;
            Subjects = [];
            Notes = [];
        }

        public ObservableCollection<Subject> Subjects { get; }
        public ObservableCollection<Note> Notes { get; }

        [ObservableProperty]
        public partial Subject? Subject { get; set; }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(InvokeCommand))]
        public partial Note? Note { get; set; }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadSubjectsAsync()
        {
            Subjects.Clear();

            using BariumContext context = await factory.CreateDbContextAsync();

            await foreach (
                Subject subject in
                context.Subjects
                .Include(x => x.Notes)
                .AsNoTracking()
                .AsAsyncEnumerable())
                Subjects.Add(subject);

            Subject = null;
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadNotesAsync()
        {
            Notes.Clear();

            if (Subject == null)
            {
                using BariumContext context = await factory.CreateDbContextAsync();
                await foreach (
                    Note note in context.Notes)
                    Notes.Add(note);

                return;
            }

            foreach (
                Note note1 in Subject.Notes)
                Notes.Add(note1);
        }

        private bool CanInvoke()
        {
            return Note is not null;
        }

        [RelayCommand(CanExecute = nameof(CanInvoke))]
        private void Invoke()
        {
            if (Note is null)
                return;

            WeakReferenceMessenger.Default.Send(new NoteInvokedMessage(Note));
        }
    }
}
