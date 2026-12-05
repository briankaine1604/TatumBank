# TatumBankSolution


## Database Setup

### 1. Start SQL Server

- **Docker users:** From the project root inside visual studio (where `docker-compose.yml` is located), run `docker compose up -d`.
- **Non-Docker user:** Start your local SQL Server instance use the same username and password to avoid connection issues.

### 2. Connect to the database

Connect to `localhost,1433` using:

- **Username:** `sa`
- **Password:** `TatumDev!2026`

### 3. Create the database

1. Open `TatumBank.Infrastructure/Database/Scripts/000_CreateSchema.sql` in Visual Studio.
2. Connect to your SQL Server instance.
3. Execute the script.
4. Refresh your databases. You should see `TatumBank`.

### 4. Configure the API

Add the connection string to `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Server=localhost,1433;Database=TatumBank;User Id=sa;Password=TatumDev!2026;TrustServerCertificate=True"
  }
}
```

### 5. Run the API

You should now be able to run the API from Visual Studio.

### Database Changes

Whenever we make database changes:

1. Create a new numbered SQL script for the change.
2. Keep the individual scripts in the `Scripts` folder.
3. Update `000_CreateSchema.sql` to include the change for fresh database setups.
4. Commit and push the scripts so everyone can pull the changes.

**Important:** Run `000_CreateSchema.sql` only when setting up a fresh database. If your database already exists, run only the new SQL scripts you haven't applied yet.
