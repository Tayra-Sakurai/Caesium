// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Barium.Contexts;
using Barium.Messages;
using Barium.Models;
using Barium.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Windows.Storage;

namespace Barium.ViewModels
{
    public partial class NoteViewModel : ObservableValidator
    {
        private readonly INoteTakingService noteTakingService;
        private readonly IRecordingService recordingService;
        private readonly IDbContextFactory<BariumContext> dbContextFactory;

        private Note note;

        public NoteViewModel(
            INoteTakingService noteTakingService,
            IRecordingService recordingService,
            IDbContextFactory<BariumContext> dbContextFactory)
        {
            this.dbContextFactory = dbContextFactory;
            this.noteTakingService = noteTakingService;
            this.recordingService = recordingService;

            note = new();

            ErrorsChanged += NoteViewModel_ErrorsChanged;
        }

        private void NoteViewModel_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        public ObservableCollection<Subject> Subjects { get; } = [];

        [Required]
        public Subject? Subject
        {
            get => Subjects.FirstOrDefault(s => s.Id == note.SubjectId);
            set
            {
                noteTakingService.SubjectName = value?.Name ?? string.Empty;
                if (value is null)
                {
                    OnPropertyChanged();
                    return;
                }

                if (value.Id != note.SubjectId)
                {
                    note.SubjectId = value.Id;
                    OnPropertyChanged();
                }
            }
        }

        [Required]
        public string Notes
        {
            get => note.Notes;
            set => SetProperty(note.Notes, value, note, (m, v) => m.Notes = v, true);
        }

        public string NoteStorageFilePath
        {
            get => note?.FilePath ?? string.Empty;
            set => SetProperty(note.FilePath, value, note, (m, v) => m.FilePath = v, true);
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        public async Task LoadAsync()
        {
            using BariumContext bariumContext = await dbContextFactory.CreateDbContextAsync();

            Subjects.Clear();
            await foreach (
                Subject subject in
                bariumContext.Subjects
                .AsNoTracking()
                .AsAsyncEnumerable())
                Subjects.Add(subject);
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            IStorageFile? storageFile = string.IsNullOrEmpty(NoteStorageFilePath) ? await WeakReferenceMessenger.Default.Send(new FileSaveRequestMessage()) : await StorageFile.GetFileFromPathAsync(NoteStorageFilePath);

            if (storageFile is not null)
                await FileIO.WriteTextAsync(storageFile, Notes, Windows.Storage.Streams.UnicodeEncoding.Utf8);

            using (BariumContext bariumContext = await dbContextFactory.CreateDbContextAsync())
            {
                note.Subject = null;

                bariumContext.Update(note);
                await bariumContext.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(note));
        }

        private bool CanSave()
        {
            return !HasErrors;
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task RequestPickUpAsync()
        {
            IStorageFile? storageFile = await WeakReferenceMessenger.Default.Send(new FileSaveRequestMessage());

            if (storageFile is not null)
                NoteStorageFilePath = storageFile.Path;
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task RemoveAsync()
        {
            using (BariumContext bariumContext = await dbContextFactory.CreateDbContextAsync())
            {
                note.Subject = null;

                bariumContext.Remove(note);
                await bariumContext.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new NoteUpdatedMessage(note));
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanRecord))]
        private async Task RecordAsync()
        {
            await recordingService.StartRecordingAsync();
            RecordCommand.NotifyCanExecuteChanged();
            TakeNotesCommand.NotifyCanExecuteChanged();
        }

        private bool CanRecord()
        {
            return !recordingService.Recording;
        }

        private bool CanTranscribe()
        {
            return recordingService.Recording;
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanTranscribe))]
        private async Task TakeNotesAsync()
        {
            string transcription = await recordingService.TranscribeAsync();

            Notes = await noteTakingService.TakeNotesAsync(transcription);

            RecordCommand.NotifyCanExecuteChanged();
            TakeNotesCommand.NotifyCanExecuteChanged();
        }

        public async Task InitializeForExistingNoteAsync(Note note)
        {
            this.note = note;

            using (BariumContext bariumContext = await dbContextFactory.CreateDbContextAsync())
            {
                Subject? subject = await bariumContext.Subjects.FirstOrDefaultAsync(x => x.Id == note.SubjectId);

                noteTakingService.SubjectName = subject?.Name ?? string.Empty;
            }

            OnPropertyChanged(nameof(Notes));
            OnPropertyChanged(nameof(NoteStorageFilePath));
            OnPropertyChanged(nameof(Subject));
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task OverwriteFromFileAsync()
        {
            IStorageFile? storageFile = await WeakReferenceMessenger.Default.Send(new FilePickRequestMessage());
            if (storageFile == null)
                return;
            Notes = await FileIO.ReadTextAsync(storageFile, Windows.Storage.Streams.UnicodeEncoding.Utf8);
            NoteStorageFilePath = storageFile.Path;
        }
    }
}
