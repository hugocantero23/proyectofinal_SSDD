FROM mcr.microsoft.com/dotnet/sdk:10.0

LABEL maintainer="SSDD"

WORKDIR /source

COPY contracts /source/contracts
COPY src/Game.Core /source/src/Game.Core
COPY src/Game.Server /source/src/Game.Server

RUN rm -rf src/*/bin src/*/obj
RUN dotnet publish src/Game.Server/Game.Server.csproj -c Release -o /app

WORKDIR /app

ENV GAME_SERVER_URL=http://0.0.0.0:5000
ENV RabbitMQ__Host=rabbitmq
ENV RabbitMQ__Port=5672

EXPOSE 5000

CMD ["sh", "-c", "sleep 15 && dotnet Game.Server.dll"]
