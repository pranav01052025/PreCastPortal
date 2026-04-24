using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SourceCode.Controllers;
using SourceCode.Controllers.ProjectServices;
using SourceCode.Models.Notification;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SourceCode.Helper
{
    public class NotificationService
    {
        private readonly HttpClient httpClient;

        public NotificationService(string BaseURL)
        {
            httpClient = new HttpClient();
            httpClient.BaseAddress = new Uri(BaseURL.ToString());
        }

        public async Task<bool> SendNotification(NotificationModel notification)
        {
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(notification), Encoding.UTF8, "application/json");

                var url = httpClient.BaseAddress + "api/Notification";
                var response = await httpClient.PostAsync(url, content); // login API endpoint
                Console.WriteLine($"response: {response}");
                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Result: {result}");
                var statusCode = response.StatusCode;
                Console.WriteLine($"Status Code: {statusCode}");
                if (response.IsSuccessStatusCode)
                {
                    var result1 = await response.Content.ReadAsStringAsync();
                    var notificationResponse = JsonConvert.DeserializeObject<NotificationResponse>(result);

                    Console.WriteLine(notificationResponse.Message);

                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                LogWriteController.SendErrorToText("SendNotification", ex.Message);
                return false;
            }
        }

        public async Task<bool> AddUserToNotificationPortal(AddUserModel user)
        {
            var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");
            try
            {
                var url = httpClient.BaseAddress + "api/Notification/AddUser";
                var response = await httpClient.PostAsync(url, content); 
                Console.WriteLine($"response: {response}");
                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Result: {result}");
                var statusCode = response.StatusCode;
                Console.WriteLine($"Status Code: {statusCode}");
                if (response.IsSuccessStatusCode)
                {
                    var result1 = await response.Content.ReadAsStringAsync();
                    var notificationResponse = JsonConvert.DeserializeObject<NotificationResponse>(result);

                    Console.WriteLine(notificationResponse.Message);

                    return true;
                }
                else
                {
                    return false;
                }
            }catch(Exception ex)
            {
                LogWriteController.SendErrorToText("AddUserToNotificationPortal", ex.Message);
            }
            return false;
        }

        public async Task<NotificationList> GetNotifications(string userId, string FromDate, string ToDate)
        {
            try
            {

                var url = httpClient.BaseAddress + "api/Notification/GetNotifications/" + userId + "/-/-/" + FromDate + "/" + ToDate; 
                var response = await httpClient.GetAsync(url); 
                Console.WriteLine($"response: {response}");
                var result = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Result: {result}");
                var statusCode = response.StatusCode;
                Console.WriteLine($"Status Code: {statusCode}");
                if (response.IsSuccessStatusCode)
                {
                    var result1 = await response.Content.ReadAsStringAsync();
                    var notificationResponse = JsonConvert.DeserializeObject<NotificationList>(result);
                    return notificationResponse;
                }
                else
                {
                    return new NotificationList { };
                }
            }catch(Exception ex)
            {
                LogWriteController.SendErrorToText("GetNotification", ex.Message);
            }
            return new NotificationList { };
        }
    }

    public class NotificationList
    {
        public int StatusCode { get; set; }
        public List<NotificationWithAttachments> Notifications { get; set; }
    }

    public class NotificationWithAttachments
    {
        public Notification Notification { get; set; }
        public List<Files> Files { get; set; }

    }
    public class Notification
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string NotificationType { get; set; }
        public string? DoorGroupModule { get; set; }
        public string? ProjectModule { get; set; }
        public string? HardwaresetModule { get; set; }
        public string? DoorId { get; set; }
        public string? SenderId { get; set; }
        public string? ReceiverId { get; set; }
        public DateTime CreatedOn { get; set; }
        public bool IsRead { get; set; }
        public bool IsGroup { get; set; }
        public int? ParentNotificationId { get; set; }
        public string? SenderName { get; set; }
    }

    public class Files
    {
        public int Id { get; set; }
        public int NotificationId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
    }
}
