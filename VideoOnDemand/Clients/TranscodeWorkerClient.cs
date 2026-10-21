namespace VideoOnDemand.Clients
{
    public class TranscodeWorkerClient(HttpClient httpClient)
    {
        public async Task<HttpResponseMessage> ForcedTranscodeAsync(int mediaAssetId)
        {
            return await httpClient.PostAsync($"/api/transcode/{mediaAssetId}/force", null);
        }
    }
}
