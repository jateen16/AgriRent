@echo off
title AgriRent - Live Online Sharing
color 0A
cls
echo ===================================================================
echo     AgriRent - Agriculture Farm Equipment Rental System
echo                 LIVE ONLINE SHARING LAUNCHER
echo ===================================================================
echo.
echo Starting website and generating secure public HTTPS evaluation link...
echo.

powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0share_online.ps1"

pause
