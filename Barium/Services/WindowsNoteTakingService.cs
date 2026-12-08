// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using Barium.Contexts;
using Barium.Models;
using Microsoft.Agents.AI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Barium.Services
{
    public class WindowsNoteTakingService : INoteTakingService
    {
        private readonly VectorStore vectorStore;
        private readonly AIAgent agent;
        private readonly AIAgent questionAgent;
        private readonly IDbContextFactory<BariumContext> factory;

        public WindowsNoteTakingService(VectorStore vectorStore, IChatClient client, IDbContextFactory<BariumContext> factory)
        {
            this.vectorStore = vectorStore;

            TextSearchProviderOptions searchProviderOptions = new()
            {
                SearchTime = TextSearchProviderOptions.TextSearchBehavior.BeforeAIInvoke,
            };

            agent = client.AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Barium",
                ChatOptions = new()
                {
                    Instructions = "You are a smart note taker. You should take notes from the given transcription of a lecture.",
                    Tools = new List<AITool>()
                    {
                        AIFunctionFactory.Create(GetSubjectsAsync),
                    },
                },
                AIContextProviders = new[]
                {
                    new TextSearchProvider(TextSearchesAsync, searchProviderOptions),
                },
            });
            questionAgent = client.AsAIAgent(new ChatClientAgentOptions
            {
                Name = "Lanthanium",
                ChatOptions = new()
                {
                    Instructions = "You are an assistant for a university student. You are to suggest the list of what to ask the professor of the lecture.",
                },
                AIContextProviders = new[]
                {
                    new TextSearchProvider(TextSearchesAsync, searchProviderOptions),
                },
            });
            this.factory = factory;

            SubjectName = string.Empty;
        }

        [Description("Returns the list of all available subject names.")]
        public async Task<List<string>> GetSubjectsAsync()
        {
            if (!string.IsNullOrWhiteSpace(SubjectName))
                return [SubjectName];

            using BariumContext context = await factory.CreateDbContextAsync();

            return await context.Subjects
                .Select(s => s.Name)
                .ToListAsync();
        }

        [Description("Searches notes in the past.")]
        public async Task<IEnumerable<TextSearchProvider.TextSearchResult>> TextSearchesAsync([Description("The search query to search the notes.")] string query, CancellationToken cancellationToken = default)
        {
            using VectorStoreCollection<int, NoteStoreData> vectorStoreCollection = vectorStore.GetCollection<int, NoteStoreData>("notes");

            if (!await vectorStoreCollection.CollectionExistsAsync())
                return new List<TextSearchProvider.TextSearchResult>();

            IAsyncEnumerable<VectorSearchResult<NoteStoreData>> vectorSearchResults = vectorStoreCollection.SearchAsync(query, 16);

            List<TextSearchProvider.TextSearchResult> results = [];

            await foreach (VectorSearchResult<NoteStoreData> result in vectorSearchResults)
                results.Add(new() { Text = result.Record.Notes });

            return results;
        }

        public async Task<string> TakeNotesAsync(string transcription)
        {
            using VectorStoreCollection<int, NoteStoreData> vectorStoreCollection = vectorStore.GetCollection<int, NoteStoreData>("notes");

            await vectorStoreCollection.EnsureCollectionExistsAsync();
            AgentResponse<NoteData> response = await agent.RunAsync<NoteData>(transcription);

            NoteStoreData noteStoreData = new()
            {
                Notes = response.Result.Note ?? string.Empty,
                Subject = response.Result.Subject ?? string.Empty,
            };
            await vectorStoreCollection.UpsertAsync(noteStoreData);
            return response.Result.Note ?? string.Empty;
        }

        public async Task<IList<string>> GenerateQuestionsAsync(string notes)
        {
            AgentResponse<QuestionsWrapper> response = await questionAgent.RunAsync<QuestionsWrapper>(notes);
            return response.Result.Questions;
        }

        public string SubjectName { get; set; }
    }
}
