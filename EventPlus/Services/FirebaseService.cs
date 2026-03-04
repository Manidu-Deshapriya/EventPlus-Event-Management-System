using Microsoft.JSInterop;
using EventPlus.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace EventPlus.Services
{
    public class FirebaseService
    {
        private readonly IJSRuntime _jsRuntime;

        public FirebaseService(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
        }

        public async Task<List<CampusEvent>> GetEventsAsync()
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<List<CampusEvent>>("firebaseInterop.getEvents");
        }

        private async Task EnsureFirebaseReady()
        {
            int retries = 0;
            while (retries < 20)
            {
                try {
                    var ready = await _jsRuntime.InvokeAsync<bool>("window.checkInterop");
                    if (ready) return;
                } catch { }
                await Task.Delay(500);
                retries++;
            }
        }

        public async Task<CampusEvent?> GetEventByIdAsync(string id)
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<CampusEvent>("firebaseInterop.getEventById", id);
        }

        public async Task<ActionResult> SaveEventAsync(CampusEvent campusEvent)
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<ActionResult>("firebaseInterop.saveEvent", campusEvent);
        }

        public class ActionResult
        {
            [JsonPropertyName("success")]
            public bool Success { get; set; }

            [JsonPropertyName("id")]
            public string? Id { get; set; }

            [JsonPropertyName("error")]
            public string? Error { get; set; }
        }

        public async Task<ActionResult> UpdateEventAsync(string id, CampusEvent campusEvent)
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<ActionResult>("firebaseInterop.updateEvent", id, campusEvent);
        }

        public async Task DeleteEventAsync(string id)
        {
            await EnsureFirebaseReady();
            await _jsRuntime.InvokeVoidAsync("firebaseInterop.deleteEvent", id);
        }

        public async Task<ActionResult> SaveRSVPAsync(RSVP rsvp)
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<ActionResult>("firebaseInterop.saveRSVP", rsvp);
        }

        public async Task<ActionResult> SendRSVPEmailAsync(RSVP rsvp, string eventTitle)
        {
            return await _jsRuntime.InvokeAsync<ActionResult>("firebaseInterop.sendRSVPEmail", rsvp, eventTitle);
        }

        public async Task<List<RSVP>> GetRSVPsAsync()
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<List<RSVP>>("firebaseInterop.getRSVPs");
        }

        public async Task SaveFeedbackAsync(EventFeedback feedback)
        {
            await _jsRuntime.InvokeVoidAsync("firebaseInterop.saveFeedback", feedback);
        }

        public async Task<List<EventFeedback>> GetFeedbacksAsync()
        {
            await EnsureFirebaseReady();
            return await _jsRuntime.InvokeAsync<List<EventFeedback>>("firebaseInterop.getFeedbacks");
        }

        public async Task<string?> UploadImageAsync(System.IO.Stream fileStream, string fileName)
        {
            using var streamRef = new DotNetStreamReference(fileStream);
            var result = await _jsRuntime.InvokeAsync<UploadResult>("firebaseInterop.uploadImage", streamRef, fileName);
            return result.Success ? result.Url : null;
        }

        private class UploadResult
        {
            public bool Success { get; set; }
            public string? Url { get; set; }
            public string? Error { get; set; }
        }
    }
}
