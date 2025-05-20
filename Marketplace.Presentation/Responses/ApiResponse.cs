﻿namespace Marketplace.Presentation.Responses;

/// <summary>
/// Base API response class for standardizing API responses
/// </summary>
/// <typeparam name="T">Type of data being returned</typeparam>
public class ApiResponse<T>
{
    /// <summary>
    /// Indicates whether the request was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Message providing additional information about the response
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// The data payload of the response
    /// </summary>
    public T? Data { get; set; }

    /// <summary>
    /// Additional error details (only populated for error responses)
    /// </summary>
    public object? Errors { get; set; }

    // Конструктор за замовчуванням
    public ApiResponse() { }

    // Конструктор з параметрами
    public ApiResponse(bool success, string? message = null, T? data = default, object? errors = null)
    {
        Success = success;
        Message = message;
        Data = data;
        Errors = errors;
    }

    /// <summary>
    /// Creates a successful response with data
    /// </summary>
    public static ApiResponse<T> SuccessWithData(T data, string? message = null)
    {
        return new ApiResponse<T>(true, message, data);
    }

    /// <summary>
    /// Creates a successful response with a message but no data
    /// </summary>
    public static ApiResponse<T> SuccessWithMessage(string message)
    {
        return new ApiResponse<T>(true, message);
    }

    /// <summary>
    /// Creates a failure response with a message
    /// </summary>
    public static ApiResponse<T> Failure(string message)
    {
        return new ApiResponse<T>(false, message);
    }

    /// <summary>
    /// Creates a failure response with a message and error details
    /// </summary>
    public static ApiResponse<T> Failure(string message, object errors)
    {
        return new ApiResponse<T>(false, message, default, errors);
    }

    /// <summary>
    /// Creates a validation failure response with error details
    /// </summary>
    public static ApiResponse<T> ValidationFailure(object errors)
    {
        return new ApiResponse<T>(false, "Помилка валідації даних.", default, errors);
    }
}

/// <summary>
/// Non-generic version of ApiResponse for responses without data
/// </summary>
public class ApiResponse
{
    /// <summary>
    /// Indicates whether the request was successful
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Message providing additional information about the response
    /// </summary>
    public string? Message { get; set; }

    /// <summary>
    /// Additional error details (only populated for error responses)
    /// </summary>
    public object? Errors { get; set; }

    // Конструктор за замовчуванням
    public ApiResponse() { }

    // Конструктор з параметрами
    public ApiResponse(bool success, string? message = null, object? errors = null)
    {
        Success = success;
        Message = message;
        Errors = errors;
    }

    /// <summary>
    /// Creates a successful response with an optional message
    /// </summary>
    public static ApiResponse SuccessResponse(string? message = null)
    {
        return new ApiResponse(true, message);
    }

    /// <summary>
    /// Creates a failure response with a message
    /// </summary>
    public static ApiResponse Failure(string message)
    {
        return new ApiResponse(false, message);
    }

    /// <summary>
    /// Creates a failure response with a message and error details
    /// </summary>
    public static ApiResponse Failure(string message, object errors)
    {
        return new ApiResponse(false, message, errors);
    }

    /// <summary>
    /// Creates a validation failure response with error details
    /// </summary>
    public static ApiResponse ValidationFailure(object errors)
    {
        return new ApiResponse(false, "Помилка валідації даних.", errors);
    }
}
