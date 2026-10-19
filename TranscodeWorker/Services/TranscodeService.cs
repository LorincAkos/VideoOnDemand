using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Text;
using TranscodeWorker.Services.Interfaces;

namespace TranscodeWorker.Services
{
    internal class TranscodeService(
    IHttpClientFactory httpClientFactory,
    TranscodeExecutionTracker tracker,
    ILogger<TranscodeService> logger)
    //: ITranscodeService
    {
        //public async Task ExecutePendingAsync(
        //CancellationToken cancellationToken)
        //{
        //    var client = httpClientFactory.CreateClient("VideoApi");

        //    var mediaAssets = await client.GetFromJsonAsync<
        //        List<MediaAssetDto>>(
        //            "api/MediaAsset/Uploaded",
        //            cancellationToken) ?? [];

        //    foreach (var mediaAsset in mediaAssets)
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        await ExecuteSingleAsync(
        //            mediaAsset.Id,
        //            false,
        //            cancellationToken);
        //    }
        //}

        //public async Task ExecuteSingleAsync(
        //    int mediaAssetId,
        //    bool isForced,
        //    CancellationToken cancellationToken)
        //{
        //    if (!tracker.TryStart(mediaAssetId))
        //    {
        //        logger.LogInformation(
        //            "MediaAsset {Id} is already being transcoded.",
        //            mediaAssetId);

        //        return;
        //    }

        //    try
        //    {
        //        await ProcessAsync(
        //            mediaAssetId,
        //            isForced,
        //            cancellationToken);
        //    }
        //    finally
        //    {
        //        tracker.Complete(mediaAssetId);
        //    }
        //}

        //private async Task ProcessAsync(
        //    int mediaAssetId,
        //    bool isForced,
        //    CancellationToken cancellationToken)
        //{
        //    var client = httpClientFactory.CreateClient("VideoApi");

        //    // Get media asset information
        //    var mediaAsset = await client.GetFromJsonAsync<MediaAssetDto>(
        //        $"api/MediaAsset/{mediaAssetId}",
        //        cancellationToken);

        //    if (mediaAsset is null)
        //        throw new InvalidOperationException(
        //            $"MediaAsset {mediaAssetId} was not found.");

        //    // Create transcoding log
        //    // Update MediaAsset status to Processing
        //    // Execute FFmpeg
        //    // Update MediaAsset status to Completed
        //    // Update transcoding log

        //    logger.LogInformation(
        //        "Transcoding MediaAsset {Id}, Forced: {Forced}",
        //        mediaAssetId,
        //        isForced);

        //    await ExecuteFfmpegAsync(
        //        mediaAsset,
        //        cancellationToken);
        //}

        //private async Task ExecuteFfmpegAsync(
        //    MediaAssetDto mediaAsset,
        //    CancellationToken cancellationToken)
        //{
        //    // Your existing FFmpeg transcoding implementation
        //    // should be called here.

        //    await Task.CompletedTask;
        //}
    }
}
