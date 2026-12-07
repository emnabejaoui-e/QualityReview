# QualityReview

An ASP.NET Core MVC application for managing image-based quality inspections.

## What works today

- Upload and validate an image with ImageSharp.
- Save a PNG copy with a unique filename.
- Store the original filename, saved filename and image dimensions in SQLite using Entity Framework Core.

## Planned features

- Inspection history in the web interface.
- Batch image upload.
- Defect detection with visual highlights.
