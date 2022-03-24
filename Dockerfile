#Part 1
FROM mcr.microsoft.com/dotnet/sdk:6.0-focal AS base

# Build app from sdk image
WORKDIR /src
COPY . .
RUN dotnet publish "MsCbm.sln" -c Release -o /app /p:VersionPrefix=#{major-minor}#.#{patch}# /p:VersionSuffix=#{suffix-version}#

#Part 2
FROM mcr.microsoft.com/dotnet/aspnet:6.0-focal AS final

# Change timezone to local time
ENV TZ 'Asia/Jakarta'
RUN echo $TZ > /etc/timezone && \
apt-get update && apt-get install -y tzdata && \
rm /etc/localtime && \
ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && \
dpkg-reconfigure -f noninteractive tzdata && \
apt-get clean

ENV DOTNET_TieredPGO=1
ENV DOTNET_ReadyToRun=0
ENV DOTNET_TC_QuickJitForLoops=1

# Copy to runtime image
WORKDIR /app
COPY --from=base /app .

ENTRYPOINT ["dotnet", "MsCbm.Api.dll" ,"--urls", "http://*:8080"]