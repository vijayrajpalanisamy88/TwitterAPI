@echo off
:loop
echo Starting your task...

rem Run your executable
start "" "C:\Users\Administrator\Desktop\Crypto Talkies\Crypto Talkies Automated Jobs\Youtube Videos\bin\Debug\YouTubeVideos.exe"

echo Task completed.  >> "C:\Users\Administrator\Desktop\Crypto Talkies\Crypto Talkies Automated Jobs\Youtube Videos\logfile.txt" Waiting 8 hours for the next execution...

rem Wait for 8 hours (8 hours = 8 * 3600 seconds = 28800 seconds)
timeout /t 28800 /nobreak

rem Go back to the loop
goto loop
