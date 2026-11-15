@echo off
title AgriRent - Stop Sharing
color 0C
cls
echo Stopping AgriRent and online tunnel processes...
taskkill /F /IM AgricultureEquipmentRental.exe >nul 2>&1
taskkill /F /IM cloudflared.exe >nul 2>&1
echo Done! The website is no longer being shared online.
echo.
pause
