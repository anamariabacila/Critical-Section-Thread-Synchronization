# Critical Section Thread Synchronization

This project is a C# console application created for an Operating Systems laboratory assignment.  
It demonstrates how multiple threads can safely access a shared resource by using a Windows API critical section.

## Overview

The application creates two worker threads that repeatedly increment a shared global counter.  
Because both threads access the same variable, synchronization is required in order to avoid race conditions.

To solve this, the program uses a `CRITICAL_SECTION`, which allows only one thread at a time to enter the protected section of code where the counter is modified.

## Features

- Creates two threads using the Windows API `CreateThread` function
- Uses a shared global counter
- Protects the shared counter with a critical section
- Demonstrates thread synchronization and race condition prevention
- Waits for both threads to finish before closing the application
- Cleans up thread handles and the critical section properly

## Technologies Used

- C#
- .NET
- Windows API
- `kernel32.dll`
- Console Application

## Project Structure

```text
Critical-Section-Thread-Synchronization/
│
├── lab4_SO/
│   ├── Program.cs
│   ├── WinApiClass.cs
│   └── lab4_SO.csproj
│
├── lab4_SO.slnx
├── .gitignore
├── .gitattributes
└── README.md
