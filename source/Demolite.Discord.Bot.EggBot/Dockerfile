FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Demolite.Discord.Bot.EggBot/Demolite.Discord.Bot.EggBot.csproj", "Demolite.Discord.Bot.EggBot/"]
COPY ["Demolite.Discord.Core/Demolite.Discord.Core.csproj", "Demolite.Discord.Core/"]
RUN dotnet restore "Demolite.Discord.Bot.EggBot/Demolite.Discord.Bot.EggBot.csproj"
COPY . .
WORKDIR "/src/Demolite.Discord.Bot.EggBot"
RUN dotnet build "./Demolite.Discord.Bot.EggBot.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Demolite.Discord.Bot.EggBot.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Demolite.Discord.Bot.EggBot.dll"]
