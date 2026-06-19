# Plan Review System

An AI-powered engineering plan review platform that automates the review of civil/land development plan sets submitted to municipalities.

## Overview

Engineers upload plan sets (PDFs) to SharePoint. The system retrieves each document, sends pages to GPT-4.1 Vision via the AgileDD API for visual analysis, and stores structured review results in SQL Server. Results are returned to the requester through a Power App interface.

## Architecture

```
Power App → SQL (PlanReview_Run) → SharePoint (PlanReviewFiles)
                                         ↓
                               AgileDD API (GPT-4.1 Vision)
                                         ↓
                              SQL (review results) → Power App
```

## Key Files

| File | Description |
|------|-------------|
| `PlanReview.cs` | Core orchestration: fetches run config from SQL, retrieves documents from SharePoint, sends to AgileDD, stores results |
| `AgileDDApi.cs` | HTTP client wrapper for the AgileDD ML + GPT-4.1 Vision API |

## Tech Stack

- **AI**: AgileDD API (GPT-4.1 Vision)
- **Storage**: SharePoint document library, SQL Server
- **Auth**: Microsoft Graph API (SharePoint access)
- **Platform**: ASP.NET Web API (Azure App Service)

## Configuration

All secrets are injected via `Web.config` `<appSettings>`:

```
pappsDBSource         - SQL Server connection (host)
pappsDBUserId         - SQL username
pappsDBPassword       - SQL password
agileDDApiKey         - AgileDD API key
sharePointClientId    - Azure AD app client ID
sharePointClientSecret - Azure AD app client secret
sharePointTenantId    - Azure AD tenant ID
```

## How It Works

1. A Power App triggers a plan review run and writes a record to `PlanReview_Run` in SQL
2. `ProcessPlanReviewAsync(runId)` fetches the run config and retrieves uploaded PDFs from SharePoint
3. Each document page is sent to AgileDD (GPT-4.1 Vision) for automated redline/comment generation
4. Results are written back to SQL and surfaced in the Power App
