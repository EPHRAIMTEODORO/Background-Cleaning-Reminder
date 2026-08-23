# Cleaning Rotation Reminder

Backend-only .NET 8 Worker Service that sends one weekly email reminder with the current month's cleaning assignments.

## Next.js Web App

This repository also contains the small Next.js cleaning assignment web app in:

```text
CleaningAssignmentWebApp/
```

Use that folder as the Vercel project root if you want to deploy the web app.

## Configuration

Keep personal data out of `appsettings.json`. The app reads configuration from environment variables, and it also loads a local `.env` file automatically for development.

The real `.env` file is ignored by git. Use `deploy/cleaning-rotation-reminder.env.example` as the safe template.

Configured through env vars:

- `CleaningRotation__Rooms`: room names and residents.
- `CleaningRotation__Tasks`: cleaning tasks. The number of tasks must match the number of rooms.
- `CleaningRotation__Email`: email sender and delivery method.
- `CleaningRotation__WeeklySchedule`: weekly send day and server-local send time.
- `CleaningRotation__RotationStartMonth`: the month where room 1 receives task 1, room 2 receives task 2, and room 3 receives task 3.

The rotation moves monthly like this:

- Month 1: Room 1 -> Task 1, Room 2 -> Task 2, Room 3 -> Task 3
- Month 2: Room 1 -> Task 3, Room 2 -> Task 1, Room 3 -> Task 2

## Tests

Run the lightweight test runner:

```bash
dotnet run --project Tests/CleaningRotationReminder.Tests.csproj
```

The tests cover the monthly rotation behavior and startup configuration validation.

## Publish For Ubuntu

From the project directory:

```bash
dotnet publish -c Release -r linux-x64 --self-contained false -o ./publish
```

Publishing requires the .NET 8 SDK on the machine where you run `dotnet publish`. Running the published app on Ubuntu only requires the .NET 8 runtime.

Copy the published files to your server, for example:

```bash
sudo mkdir -p /opt/cleaning-rotation-reminder
sudo cp -r ./publish/* /opt/cleaning-rotation-reminder/
sudo chown -R www-data:www-data /opt/cleaning-rotation-reminder
```

Install the .NET 8 runtime on Ubuntu if it is not already installed:

```bash
sudo apt-get update
sudo apt-get install -y dotnet-runtime-8.0
```

## Ubuntu Server Setup With Docker

Docker is the recommended Ubuntu setup if you use SMTP, because the container includes the .NET runtime and timezone data. The `Sendmail` option is better suited to the systemd install because it relies on Ubuntu's local mail system.

These steps assume a fresh Ubuntu server and a deployment directory of `/opt/cleaning-rotation-reminder`.

### 1. Install Docker

Install Docker Engine and the Docker Compose plugin from Docker's official apt repository:

```bash
sudo apt update
sudo apt install -y ca-certificates curl
sudo install -m 0755 -d /etc/apt/keyrings
sudo curl -fsSL https://download.docker.com/linux/ubuntu/gpg -o /etc/apt/keyrings/docker.asc
sudo chmod a+r /etc/apt/keyrings/docker.asc
sudo tee /etc/apt/sources.list.d/docker.sources > /dev/null <<EOF
Types: deb
URIs: https://download.docker.com/linux/ubuntu
Suites: $(. /etc/os-release && echo "${UBUNTU_CODENAME:-$VERSION_CODENAME}")
Components: stable
Architectures: $(dpkg --print-architecture)
Signed-By: /etc/apt/keyrings/docker.asc
EOF
sudo apt update
sudo apt install -y docker-ce docker-ce-cli containerd.io docker-buildx-plugin docker-compose-plugin
```

Verify Docker:

```bash
sudo docker run hello-world
docker compose version
```

Optional: allow your current SSH user to run Docker without `sudo`, then log out and back in:

```bash
sudo usermod -aG docker "$USER"
```

### 2. Put The App On The Server

Create the deployment folder:

```bash
sudo mkdir -p /opt/cleaning-rotation-reminder
sudo chown -R "$USER":"$USER" /opt/cleaning-rotation-reminder
```

Copy or clone this project into that folder. If you are copying from your local machine, run this from the project directory on your local machine:

```bash
rsync -av --exclude bin --exclude obj --exclude publish --exclude .git ./ user@your-server:/opt/cleaning-rotation-reminder/
```

Or clone it on the server:

```bash
git clone YOUR_REPOSITORY_URL /opt/cleaning-rotation-reminder
```

Then SSH into the server and enter the app folder:

```bash
cd /opt/cleaning-rotation-reminder
```

### 3. Create The Server Env File

Create the real env file from the safe template:

```bash
cp ./deploy/cleaning-rotation-reminder.env.example ./deploy/cleaning-rotation-reminder.env
nano ./deploy/cleaning-rotation-reminder.env
```

Update at least these values:

- `TZ`: timezone used by the weekly schedule, for example `Pacific/Honolulu`.
- `CleaningRotation__RotationStartMonth`: month where the rotation starts.
- `CleaningRotation__Rooms__...`: room names, resident names, and resident emails.
- `CleaningRotation__Tasks__...`: one cleaning task per room.
- `CleaningRotation__Email__...`: SMTP sender, username, and password.

For Docker, leave `CleaningRotation__Email__DeliveryMethod=Smtp`.

Protect the env file because it contains email credentials:

```bash
chmod 600 ./deploy/cleaning-rotation-reminder.env
```

### 4. Build And Start

Build the image and start the worker in the background:

```bash
docker compose up -d --build
```

Check that it started:

```bash
docker compose ps
docker compose logs -f
```

You should see a log line with the next scheduled reminder time.

### 5. Restart, Stop, Or Update

Restart after changing `deploy/cleaning-rotation-reminder.env`:

```bash
docker compose restart
```

Stop the service:

```bash
docker compose down
```

After changing code or pulling a new version:

```bash
docker compose up -d --build
```

### 6. Troubleshooting

If the container exits immediately, check the logs:

```bash
docker compose logs --tail=200
```

Common causes are missing env values, invalid email addresses, the number of rooms not matching the number of tasks, or incorrect Gmail SMTP credentials.

If the reminder fires at the wrong hour, check `TZ` in `deploy/cleaning-rotation-reminder.env`.

## Gmail Email Setup

Create a dedicated Gmail account, then set up an App Password:

1. Go to the Google Account settings for the dedicated Gmail.
2. Enable `2-Step Verification`.
3. Open `Security` -> `App passwords`.
4. Create an app password for `Mail`.
5. Use that 16-character app password in `.env` locally or `/etc/cleaning-rotation-reminder.env` on Ubuntu.

Do not use your normal Gmail login password in this app.

Configure the environment variables like this:

```bash
CleaningRotation__Email__DeliveryMethod=Smtp
CleaningRotation__Email__FromEmail=your-dedicated-cleaning-gmail@gmail.com
CleaningRotation__Email__FromName=Cleaning Reminders
CleaningRotation__Email__Smtp__Host=smtp.gmail.com
CleaningRotation__Email__Smtp__Port=587
CleaningRotation__Email__Smtp__EnableSsl=true
CleaningRotation__Email__Smtp__UserName=your-dedicated-cleaning-gmail@gmail.com
CleaningRotation__Email__Smtp__Password=replace-with-google-app-password
```

Gmail's free sending limits are usually fine for this app because it sends one reminder per week to six residents.

## Sendmail Option

The app can also use `Sendmail`, which means it passes outgoing email to Ubuntu's local mail system. A common free setup is Postfix:

```bash
sudo apt-get update
sudo apt-get install -y postfix mailutils
```

During Postfix setup, choose `Internet Site` if you want the server to send directly. Use a real domain name for the system mail name if you have one.

Make sure this path exists:

```bash
which sendmail
```

It is usually:

```text
/usr/sbin/sendmail
```

Then set this in the environment:

```bash
CleaningRotation__Email__DeliveryMethod=Sendmail
CleaningRotation__Email__FromEmail=cleaning-reminders@your-domain.com
CleaningRotation__Email__FromName=Cleaning Reminders
CleaningRotation__Email__Sendmail__Path=/usr/sbin/sendmail
```

Test server mail outside the app:

```bash
echo "Postfix test" | mail -s "Cleaning reminder test" you@example.com
```

Direct server email is free, but delivery depends on your server and domain reputation. For best deliverability, configure DNS records for your domain: SPF, DKIM, and DMARC. Without those, some providers may mark mail as spam.

Use this option by setting `Email:DeliveryMethod` to `Sendmail`.

## systemd Service

The weekly schedule uses the server/process local timezone. Many Ubuntu servers default to UTC, so either set the server timezone:

```bash
sudo timedatectl set-timezone Pacific/Honolulu
```

Or set `TZ` in `/etc/cleaning-rotation-reminder.env` to the timezone you want the reminder schedule to use.

Copy the included service file:

```bash
sudo cp ./deploy/cleaning-rotation-reminder.service /etc/systemd/system/cleaning-rotation-reminder.service
sudo cp ./deploy/cleaning-rotation-reminder.env.example /etc/cleaning-rotation-reminder.env
sudo nano /etc/cleaning-rotation-reminder.env
sudo chown root:www-data /etc/cleaning-rotation-reminder.env
sudo chmod 640 /etc/cleaning-rotation-reminder.env
```

Or create `/etc/systemd/system/cleaning-rotation-reminder.service` manually:

```ini
[Unit]
Description=Cleaning Rotation Reminder
After=network-online.target
Wants=network-online.target

[Service]
WorkingDirectory=/opt/cleaning-rotation-reminder
ExecStart=/usr/bin/dotnet /opt/cleaning-rotation-reminder/CleaningRotationReminder.dll
Restart=always
RestartSec=10
KillSignal=SIGINT
SyslogIdentifier=cleaning-rotation-reminder
User=www-data
Environment=DOTNET_ENVIRONMENT=Production
EnvironmentFile=/etc/cleaning-rotation-reminder.env

[Install]
WantedBy=multi-user.target
```

Enable and start it:

```bash
sudo systemctl daemon-reload
sudo systemctl enable cleaning-rotation-reminder
sudo systemctl start cleaning-rotation-reminder
```

Check status and logs:

```bash
sudo systemctl status cleaning-rotation-reminder
sudo journalctl -u cleaning-rotation-reminder -f
```

Restart after changing configuration:

```bash
sudo systemctl restart cleaning-rotation-reminder
```
