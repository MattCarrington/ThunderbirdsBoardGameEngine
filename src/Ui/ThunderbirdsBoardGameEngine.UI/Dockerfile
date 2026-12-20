FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG GITHUB_PACKAGES_USERNAME
WORKDIR /repo

COPY NuGet.config Directory.Packages.props Directory.Build.props global.json ./
COPY src/ ./src/

RUN --mount=type=secret,id=github_packages_token,required=true \
    NuGetPackageSourceCredentials_GitHub="Username=${GITHUB_PACKAGES_USERNAME};Password=$(cat /run/secrets/github_packages_token);ValidAuthenticationTypes=Basic" \
    dotnet publish src/Ui/ThunderbirdsBoardGameEngine.UI/ThunderbirdsBoardGameEngine.UI.csproj \
      -c Release -o /out/ui

FROM nginx:1.31.11 AS final

COPY Docker/nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /out/ui/wwwroot/ /usr/share/nginx/html/