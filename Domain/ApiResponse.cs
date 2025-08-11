using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }

        public ApiResponse(bool success, string message, T? data)
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> SuccessResponse(T data, string message = "İşlem başarılı")
            => new(true, message, data);

        public static ApiResponse<T> FailResponse(string message)
            => new(false, message, default);

        // Overload: Validasyon gibi ek veri varsa
        public static ApiResponse<T> FailResponse(string message, T data)
           => new(false, message, data);
        
    }

}
