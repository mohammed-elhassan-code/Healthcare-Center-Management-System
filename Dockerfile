FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src

# نسخ ملفات المشاريع واستعادة الحزم
COPY ["src/ClinicFlow.Api/ClinicFlow.Api.csproj", "src/ClinicFlow.Api/"]
COPY ["src/ClinicFlow.Application/ClinicFlow.Application.csproj", "src/ClinicFlow.Application/"]
COPY ["src/ClinicFlow.Domain/ClinicFlow.Domain.csproj", "src/ClinicFlow.Domain/"]
COPY ["src/ClinicFlow.Infrastructure/ClinicFlow.Infrastructure.csproj", "src/ClinicFlow.Infrastructure/"]
RUN dotnet restore "src/ClinicFlow.Api/ClinicFlow.Api.csproj"

# نسخ بقية الكود وبناء التطبيق
COPY . .
WORKDIR "/src/src/ClinicFlow.Api"
RUN dotnet publish "ClinicFlow.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# صورة التشغيل النهائية الخفيفة
FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "ClinicFlow.Api.dll"]
