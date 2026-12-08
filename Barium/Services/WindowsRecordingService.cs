// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: AGPL-3.0-or-later

using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Text;
using Whisper.net;

namespace Barium.Services
{
    public class WindowsRecordingService : IRecordingService
    {
        private readonly WhisperFactory whisperFactory;
        private WasapiRecorder? wasapiRecorder;
        private Stream? stream;
        private WaveFileWriter? writer;

        public WindowsRecordingService(WhisperFactory whisperFactory)
        {
            this.whisperFactory = whisperFactory;
            Recording = false;
        }

        public bool Recording { get; set; }

        public async Task<string> TranscribeAsync()
        {
            if (stream == null ||
                writer == null ||
                wasapiRecorder == null)
                throw new InvalidOperationException("Transcription must not be before start recording.");

            using WhisperProcessor processor = whisperFactory.CreateBuilder()
                .WithLanguage("ja-JP")
                .Build();

            wasapiRecorder.StopRecording();
            string result = string.Empty;

            await foreach (
                SegmentData segmentData in processor.ProcessAsync(stream))
                result += segmentData.Text;

            return result;
        }

        public async Task StartRecordingAsync()
        {
            wasapiRecorder = await new WasapiRecorderBuilder()
                .WithFormat(new(16000, 16, 1))
                .BuildAsync();
            stream = new MemoryStream();
            writer = new WaveFileWriter(stream, wasapiRecorder.WaveFormat);
            wasapiRecorder.StartRecording();
            wasapiRecorder.DataAvailable += WasapiRecorder_DataAvailable;
            wasapiRecorder.RecordingStopped += WasapiRecorder_RecordingStopped;
            Recording = true;
        }

        private void WasapiRecorder_RecordingStopped(object? sender, StoppedEventArgs e)
        {
            writer?.Dispose();
            writer = null;
            wasapiRecorder?.Dispose();
            Recording = false;
        }

        private void WasapiRecorder_DataAvailable(ReadOnlySpan<byte> buffer, NAudio.CoreAudioApi.AudioClientBufferFlags flags, long devicePosition, long qpcPosition)
        {
            writer?.Write(buffer);
        }
    }
}
