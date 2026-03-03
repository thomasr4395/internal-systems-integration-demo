# Internal Systems Integration Demo

Production-style .NET 8 Worker Service demonstrating REST API integration, EF Core idempotent upserts, SQL Server data modeling, retry logic, and operational sync tracking.

## Overview

This project simulates synchronization of external system data (customers and invoices) into an internal SQL Server database.

It demonstrates:

- Background processing using .NET Worker Service
- EF Core data modeling and migrations
- Idempotent upsert logic using external identifiers
- SQL Server schema design with unique constraints
- Clean project structure and separation of concerns

## Architecture

- IntegrationDemo.Worker – background service entry point
- IntegrationDemo.Data – EF Core entities and DbContext
- IntegrationDemo.Integration – external API client layer

## Database Design Highlights

- Internal primary keys
- Unique external identifiers
- Explicit foreign key relationships
- Precision-configured monetary fields

## Status

Initial schema and project structure complete.