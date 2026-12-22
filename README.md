# 🧶 FunctionalStringExtensions

[![Build](https://github.com/ricardotondello/FunctionalStringExtensions/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/ricardotondello/FunctionalStringExtensions/actions/workflows/dotnet.yml)
[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_FunctionalStringExtensions&metric=alert_status)](https://sonarcloud.io/dashboard?id=ricardotondello_FunctionalStringExtensions)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ricardotondello_FunctionalStringExtensions&metric=coverage)](https://sonarcloud.io/component_measures?id=ricardotondello_FunctionalStringExtensions&metric=coverage)
[![NuGet latest version](https://badgen.net/nuget/v/FunctionalStringExtensions/latest)](https://nuget.org/packages/FunctionalStringExtensions)
[![NuGet downloads](https://img.shields.io/nuget/dt/FunctionalStringExtensions)](https://www.nuget.org/packages/FunctionalStringExtensions)

`FunctionalStringExtensions` is a C# library with extension methods for strings.
They make it easier to handle null or empty values, create slugs, parse enums and query strings, and filter characters.

All methods can be called on a null string.

## Installation 🚀

```shell
dotnet add package FunctionalStringExtensions
```

Then import the namespace:

```csharp
using FunctionalStringExtensions;
```

## Available Extension Methods 🛠️

### `OrDefault`

Returns the provided default value if the input string is null or empty.

**Usage:**
```csharp
string result = input.OrDefault("default value");
```

### `OrDefaultAsync`

Similar to the `OrDefault` method, this asynchronous extension returns a default value obtained from a `Task<string>` if the input string is null or empty.

**Usage:**
```csharp
string result = await input.OrDefaultAsync(Task.FromResult("default value"));
```

### `WhenNullOrEmpty`

Returns the result of the delegate if the input string is null or empty. The delegate is not called otherwise, which makes it a better fit than `OrDefault` for defaults that are expensive to create.

**Usage:**
```csharp
string result = input.WhenNullOrEmpty(() => "default value");
```

### `WhenNullOrEmptyAsync`

Similar to the `WhenNullOrEmpty` method, this asynchronous extension returns a value obtained from a `Task<string>` returned by the delegate function if the input string is null or empty.

**Usage:**
```csharp
string result = await input.WhenNullOrEmptyAsync(async () => await GetDefaultValueAsync());
```

### `OnNullOrEmpty`

Executes the provided action if the input string is null or empty.

**Usage:**
```csharp
input.OnNullOrEmpty(() => Console.WriteLine("Input is null or empty."));
```

### `OnNullOrEmptyAsync`

Similar to the `OnNullOrEmpty` method, this asynchronous extension awaits the provided task if the input string is null or empty.

**Warning:** the parameter is a `Task`, not a delegate. In the example below, `PerformAsyncAction` is called even when the string has a value. Only the awaiting is conditional.

**Usage:**
```csharp
await input.OnNullOrEmptyAsync(PerformAsyncAction());
```

### `ToSlug`

Turns the string into a lowercase slug, with words separated by underscores. Only ASCII letters, digits and underscores are kept, so accented letters act as separators.

A `RegexMatchTimeoutException` is thrown for strings that take longer than 100 milliseconds to process.

**Usage:**
```csharp
var slug = "ICH MUß EINIGE CRÈME BRÛLÉE HABEN".ToSlug(); // "ich_mu_einige_cr_me_br_l_e_haben"
```

### `ToEnum`

Parses the string to an enum value. The comparison is case-sensitive. When the string does not match, it returns the default value, which you can choose.

**Usage:**
```csharp
public enum FakeEnum
{
    Value1,
    Value2
}
```

```csharp
var result = "Value1".ToEnum<FakeEnum>(); // FakeEnum.Value1
var fallback = "Other".ToEnum(FakeEnum.Value2); // FakeEnum.Value2
```

### `OnlyLetters`

Keeps only the letters. Letters outside A to Z, such as `é`, are also kept.

**Usage:**
```csharp
var result = "abc123def456ghi".OnlyLetters(); //"abcdefghi"
```

### `OnlyNumbers`

Keeps only the digits.

**Usage:**
```csharp
var result = "abc123def456ghi".OnlyNumbers(); //"123456"
```

### `OnlyCharactersAndNumbers`

Keeps only the letters and digits. Letters outside A to Z, such as `é`, are also kept.

**Usage:**
```csharp
var result = "12.8/0';@#!%^&*()a12,9abc".OnlyCharactersAndNumbers(); //"1280a129abc"
```

### `OnlySpecialCharacters`

Keeps only the characters that are neither letters nor digits, including spaces.

**Usage:**
```csharp
var result = "12.8/0';@#!%^&*()a12,9abc".OnlySpecialCharacters(); //"./';@#!%^&*(),"
```

### `ParseQueryString`

Parses the part of the string after the first `?` into a dictionary, so you can also pass a full URL. The result is empty when the string has no `?`. A repeated key throws an `ArgumentException`.

With `autoConvertType`, values are converted to `int`, `bool` or `double` when possible.

**Usage:**
```csharp
var queryString = "?name=JohnDoe&age=30&isMember=true";
var result = queryString.ParseQueryString(autoConvertType: true);
// result will be a dictionary with keys "name", "age", "isMember"
// and corresponding values "JohnDoe", 30, true
```

## Compatibility 🧩

The package targets .NET Standard 2.1, so it works with .NET Core 3.0 and later, including all current .NET versions. It has no runtime dependencies.

The extension methods are written with the C# 14 `extension` block syntax. The compiler still emits regular extension methods, so you can call them from projects that use an older C# version. Only building this repository requires the .NET 10 SDK or later.

## Contributing 👥

Contributions are welcome! If you find a bug or have a feature request, please open an issue on GitHub.
If you would like to contribute code, please fork the repository and submit a pull request.

## License 📄

This project is licensed under the MIT License.
See [LICENSE](https://github.com/ricardotondello/FunctionalStringExtensions/blob/main/LICENSE) for more information.

## Support ☕

<a href="https://www.buymeacoffee.com/ricardotondello" target="_blank"><img src="https://cdn.buymeacoffee.com/buttons/v2/default-yellow.png" alt="Buy Me A Coffee" style="height: 60px !important;width: 217px !important;" ></a>
