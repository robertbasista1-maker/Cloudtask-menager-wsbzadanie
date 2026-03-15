# Cloud Task Manager

**Project Name:** Cloud Task Manager  
**Student Name:** Robert Basista  
**Student ID:** 66656  

---

## 1. Project Declaration

This project is a cloud-native application built using modern technologies for task and project management. It allows users to efficiently manage tasks, projects, and deadlines, with real-time synchronization and notifications.

**Technologies Used**:  
- **Frontend**: React 19
- **Backend**: Node.js 24
- **Database**: Firebase Firestore
- **Cloud Provider**: Google Cloud Platform (Firebase Hosting, Firebase Functions, Firebase Firestore)
  
---

## 2. Project Structure

The project follows a 3-layer architecture. Below is the folder structure:
cloud-app/
│
├── frontend/ # React application (UI)
│ ├── src/ # Source code
│ ├── public/ # Static assets
│ └── package.json # Frontend dependencies
│
├── backend/ # Node.js backend (API)
│ ├── src/ # Source code
│ ├── functions/ # Firebase Cloud Functions
│ └── package.json # Backend dependencies
│
├── database/ # Firebase Firestore data
│ ├── firestore.rules # Firestore security rules
│ └── firestore.indexes # Firestore indexes
│
└── docs/ # Documentation files (e.g., architecture diagram)


---

## 3. Diagram of Architecture

### **Container Diagram (C4 Level 2)**

This application is structured into 3 main containers:

1. **Frontend (UI)**
   - Built with React.
   - Allows users to interact with tasks and projects.
   - Communicates with the backend through REST APIs.

2. **Backend (API)**
   - Built with Node.js and Express.
   - Handles all business logic for managing tasks, users, and notifications.
   - Communicates with Firebase Firestore for data storage.

3. **Database**
   - Firebase Firestore serves as a NoSQL database.
   - Stores tasks, user data, project data, etc.

### **External Services**
- **Firebase Authentication**: Handles user authentication.
- **Firebase Cloud Messaging (FCM)**: Used for sending notifications to users about task updates.

Here is the container diagram:

+--------------------------------------------------------+
|                    Frontend (UI)                      |
|                                                        |
| - React-based app with task management functionality  |
| - Uses Firebase Authentication for user login         |
+--------------------------------------------------------+
              |                          |
              v                          v
+------------------------+    +------------------------+
| Backend (API)           |    | Firebase Firestore      |
| - Node.js with Express  |    | - Stores tasks          |
| - REST APIs for tasks   |    | - Stores user data      |
| - Firebase Functions    |    | - Supports real-time    |
+------------------------+    +------------------------+
              |                          |
              v                          v
+----------------------------------------+
| Firebase Cloud Messaging (FCM)        |
| - Sends push notifications to users   |
+----------------------------------------+

---

## 4. Technology Stack

- **Frontend**: React 19, Firebase Authentication, Firebase Hosting
- **Backend**: Node.js 24, Express, Firebase Functions
- **Database**: Firebase Firestore
- **Deployment**: Firebase Hosting, Firebase Functions, Firebase Cloud Messaging
- **Cloud Provider**: Google Cloud Platform

---

## 5. Setup and Installation

### Prerequisites:
- Node.js (v14 or higher)
- Firebase CLI
- A Google Cloud account

### Steps to Run the Project Locally:

1. Clone the repository:
   ```bash
   git clone https://github.com/robertbasista1-maker/Cloudtask-menager-wsbzadanie
   cd cloud-task-manager
