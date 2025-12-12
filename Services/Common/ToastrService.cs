using Microsoft.JSInterop;

namespace StudentManagement.Services.Common
{
    public class ToastrService
    {
        public async Task ToastrMessage(string message,string title,IJSRuntime js,string messageType)
        {
            try
            {
                if (messageType == "success")
                {
                    await js.InvokeVoidAsync("toastrHelper.success", message, title);
                }
                else if (messageType == "error")
                {
                    await js.InvokeVoidAsync("toastrHelper.error", message, title);
                }
                else if (messageType == "warning")
                {
                    await js.InvokeVoidAsync("toastrHelper.warning", message, title);
                }
                else
                {
                    await js.InvokeVoidAsync("toastrHelper.info", message, title);
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }
    }
}
