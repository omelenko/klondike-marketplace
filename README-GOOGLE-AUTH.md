# Google OAuth Setup for Klondike Marketplace

This document provides instructions for setting up Google OAuth authentication for the Klondike Marketplace application.

## Prerequisites

- A Google account
- Access to the [Google Cloud Console](https://console.cloud.google.com/)

## Steps to Configure Google OAuth

### 1. Create a Google Cloud Project

1. Go to the [Google Cloud Console](https://console.cloud.google.com/)
2. Click on the project dropdown at the top of the page
3. Click "New Project"
4. Enter a name for your project (e.g., "Klondike Marketplace")
5. Click "Create"

### 2. Configure the OAuth Consent Screen

1. In your new project, navigate to "APIs & Services" > "OAuth consent screen"
2. Select "External" as the user type (unless you have a Google Workspace organization)
3. Click "Create"
4. Fill in the required information:
   - App name: "Klondike Marketplace"
   - User support email: Your email address
   - Developer contact information: Your email address
5. Click "Save and Continue"
6. Skip adding scopes by clicking "Save and Continue"
7. Add test users if needed, then click "Save and Continue"
8. Review your settings and click "Back to Dashboard"

### 3. Create OAuth Client ID

1. Navigate to "APIs & Services" > "Credentials"
2. Click "Create Credentials" > "OAuth client ID"
3. Select "Web application" as the application type
4. Name: "Klondike Web Client"
5. Add Authorized JavaScript origins:
   - For development: `http://localhost:3000` and `http://localhost:3001`
   - For production: Your production domain (e.g., `https://klondike-marketplace.com`)
6. Click "Create"
7. A popup will display your Client ID and Client Secret. Copy these values.

### 4. Configure the Application

#### Backend Configuration

1. Open `Marketplace.Presentation/appsettings.json`
2. Update the Google authentication settings:
   ```json
   "Authentication": {
     "Google": {
       "ClientId": "YOUR_GOOGLE_CLIENT_ID",
       "ClientSecret": "YOUR_GOOGLE_CLIENT_SECRET"
     }
   }
   ```
3. Replace `YOUR_GOOGLE_CLIENT_ID` and `YOUR_GOOGLE_CLIENT_SECRET` with the values from step 3.7

#### Frontend Configuration

1. Open `frontend/src/config/google-auth.js`
2. Update the Google client ID:
   ```javascript
   export const GOOGLE_CLIENT_ID = 'YOUR_GOOGLE_CLIENT_ID';
   ```
3. Replace `YOUR_GOOGLE_CLIENT_ID` with the client ID from step 3.7

## Testing Google OAuth

1. Start the application
2. Navigate to the login page
3. Click the "Google" button
4. You should be redirected to Google's authentication page
5. After successful authentication, you should be redirected back to the application and logged in

## Troubleshooting

### Common Issues

1. **"Error: redirect_uri_mismatch"**
   - Make sure the domain you're accessing the application from is listed in the Authorized JavaScript origins

2. **"Error: invalid_client"**
   - Double-check that you've correctly copied the Client ID and Client Secret

3. **"Google Sign-In is not available"**
   - Check the browser console for errors
   - Ensure the Google Identity Services script is loading correctly

### Debugging

- Check the browser console for any JavaScript errors
- Check the backend logs for any authentication errors
- Verify that the Google Cloud Console project has the necessary APIs enabled

## Additional Resources

- [Google Identity Services Documentation](https://developers.google.com/identity/gsi/web/guides/overview)
- [Google OAuth 2.0 for Web Server Applications](https://developers.google.com/identity/protocols/oauth2/web-server)
