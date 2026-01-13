# verdo
RVI project.

## Troubleshooting

If you encounter the following error:

    An error occurred while resolving packages:
      Project has invalid dependencies:
        com.unity.xr.openxr.picoxr: The file [Unity OpenXR IntegrationSDK-1.4.0-20250407/package.json] cannot be found

You should manually modify the path (line example below) in the `Packages/manifest.json` according to where you have the package on your system.

```json
"com.unity.xr.openxr.picoxr": "file:./config/Unity OpenXR IntegrationSDK-1.4.0-20250407",
```
