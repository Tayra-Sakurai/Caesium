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
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Barium.ViewModels
{
    public partial class SubjectViewModel : ObservableValidator
    {
        private Subject subject;
        private readonly IDbContextFactory<BariumContext> factory;

        public SubjectViewModel(IDbContextFactory<BariumContext> factory)
        {
            this.factory = factory;
            subject = new();

            ErrorsChanged += SubjectViewModel_ErrorsChanged;
        }

        private void SubjectViewModel_ErrorsChanged(object? sender, System.ComponentModel.DataErrorsChangedEventArgs e)
        {
            SaveCommand.NotifyCanExecuteChanged();
        }

        [Required]
        public string Name
        {
            get => subject.Name;
            set => SetProperty(subject.Name, value, subject, (m, v) => m.Name = v, true);
        }

        public void InitializeForExistingSubject(Subject subject)
        {
            this.subject = subject;
            OnPropertyChanged(nameof(Name));
        }

        [RelayCommand(AllowConcurrentExecutions = false, CanExecute = nameof(CanSave))]
        private async Task SaveAsync()
        {
            using (BariumContext context = await factory.CreateDbContextAsync())
            {
                subject.Notes.Clear();
                context.Update(subject);

                await context.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new SubjectUpdatedMessage(subject));
        }

        private bool CanSave()
        {
            return !HasErrors;
        }

        [RelayCommand(AllowConcurrentExecutions = false)]
        private async Task RemoveAsync()
        {
            using (BariumContext context = await factory.CreateDbContextAsync())
            {
                subject.Notes.Clear();
                context.Remove(subject);

                await context.SaveChangesAsync();
            }

            WeakReferenceMessenger.Default.Send(new SubjectUpdatedMessage(subject));
        }
    }
}
