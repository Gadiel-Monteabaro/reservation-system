using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Esquiu3.Api.Data;

public class MinusculasConverter<T>() : ValueConverter<T, string>(
    v => v.ToString().ToLowerInvariant(),
    v => Enum.Parse<T>(v, true)) where T : struct, Enum;