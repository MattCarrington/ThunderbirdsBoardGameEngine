try {
    $env:GITHUB_PACKAGES_USERNAME = "MattCarrington"
    $env:GITHUB_PACKAGES_TOKEN = Get-Secret `
      -Name GitHubPackagesToken -Vault LocalStore -AsPlainText

    docker compose --env-file Docker/.env `
      -f Docker/docker-compose.yml `
      -f Docker/docker-compose.test.yml `
      -f Docker/docker-compose.ui.yml `
      up -d --build --force-recreate
}
finally {
    Remove-Item Env:GITHUB_PACKAGES_TOKEN -ErrorAction SilentlyContinue
}