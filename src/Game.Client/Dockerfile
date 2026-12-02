FROM mcr.microsoft.com/dotnet/sdk:10.0

LABEL maintainer="SSDD"

WORKDIR /source

COPY contracts /source/contracts
COPY src/Game.Core /source/src/Game.Core
COPY src/Game.Client /source/src/Game.Client

RUN rm -rf src/*/bin src/*/obj
RUN dotnet publish src/Game.Client/Game.Client.csproj -c Release -o /app

WORKDIR /app

ENV GAME_SERVER_ADDRESS=http://server:5000
ENV RabbitMQ__Host=rabbitmq
ENV RabbitMQ__Port=5672
ENV TERM=xterm-256color

CMD ["dotnet", "Game.Client.dll"]
