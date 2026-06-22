# 🛰️ SNMP-Network-Monitoring

A powerful and lightweight **ASP.NET Core Web API** for monitoring Linux servers over **SNMP**.  
This project acts as an **SNMP Manager** and collects real-time infrastructure metrics such as **CPU usage**, **memory status**, **disk utilization**, and **system temperature** from Linux-based servers.

> Built for learning, labs, and as a foundation for building a custom Network Monitoring System.

---

## ✨ Features

- 📡 Monitor Linux servers using **SNMP v2c**
- 🧠 Read CPU usage per core and calculate average CPU load
- 💾 Track memory status including total, available, used, and usage percentage
- 🗄️ Monitor disk usage for configured mount points
- 🌡️ Read system temperature using **Net-SNMP extend**
- 🚀 Clean and extensible **ASP.NET Core Web API** architecture
- 📘 Built-in Swagger/OpenAPI documentation
- ⚙️ Configurable SNMP host, port, community, timeout, and OIDs
- 🧩 Suitable as a foundation for a custom **Network Monitoring System**
- 🧪 Perfect for VMware, lab environments, Linux servers, and SNMP learning

---

## 🧰 Tech Stack

- 🟣 **ASP.NET Core Web API**
- 📡 **SNMP**
- 🐧 **Net-SNMP / snmpd**
- 📦 **Lextm.SharpSnmpLib**
- 🐧 **Ubuntu Server**
- 📘 **Swagger / OpenAPI**

---

## 🏗️ Architecture Overview

`SNMP-Network-Monitoring` works as an **SNMP Manager**.

The monitored Linux machine runs an **SNMP Agent** using `snmpd`.  
The ASP.NET Core API sends SNMP `GET` and `WALK` requests over **UDP port 161**, receives raw SNMP values, processes them, and exposes clean JSON responses through REST endpoints.
```text
+-----------------------------+        SNMP GET/WALK        +--------------------------+
|                             |  UDP/161 over SNMP v2c      |                          |
|  ASP.NET Core Web API       |  ------------------------>  |  Ubuntu / Linux Server   |
|  SNMP Manager               |                             |  snmpd SNMP Agent        |
|                             |  <------------------------  |                          |
+-----------------------------+        SNMP Response        +--------------------------+
|
|
v
+-----------------------------+
| REST API Endpoints          |
| Swagger / OpenAPI UI        |
+-----------------------------+
