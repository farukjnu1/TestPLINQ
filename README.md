# 🌐 Ping Request Console App

A simple yet powerful **console application** built with **C#** to send **Ping requests** to a given **domain name or IP address**.  
This tool helps test **network connectivity**, **latency**, and **response stability** between your machine and a remote host.

---

## 🚀 Features

- 🛰️ **Ping by Domain or IP**
  - Send ICMP echo requests to a target host using either a domain name (e.g., `google.com`) or an IP address (e.g., `8.8.8.8`).

- ⚡ **Latency Measurement**
  - Displays round-trip time (RTT) for each ping request.

- 🔁 **Continuous or Limited Mode**
  - Option to send a **single ping** or **multiple ping requests** continuously until stopped.

- 📊 **Statistics Summary**
  - Calculates:
    - Minimum / Maximum / Average response time  
    - Packet loss percentage  
    - Total requests and successful responses  

- 🧾 **Logging Support (Optional)**
  - Save ping results to a text or log file for later analysis.

- 💡 **User-Friendly Console Output**
  - Clear and color-coded output for successful and failed pings.

---

## 🛠️ Technologies Used

| Component | Technology |
|-----------|-------------|
| **Language** | C# |
| **Framework** | .NET 6 / .NET Core / .NET Framework |
| **Networking** | `System.Net.NetworkInformation.Ping` |
| **Execution** | Console Application |

---

## 💻 Installation & Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/your-username/PingRequestConsoleApp.git

------------------------------

🧰 Usage

When you start the application, it will prompt you for input:

Enter Domain or IP to Ping: google.com
Enter Number of Pings (0 for continuous): 5

Example Output:
Pinging google.com [142.250.74.110] with 32 bytes of data:
Reply from 142.250.74.110: bytes=32 time=21ms TTL=113
Reply from 142.250.74.110: bytes=32 time=19ms TTL=113
Reply from 142.250.74.110: bytes=32 time=20ms TTL=113
Reply from 142.250.74.110: bytes=32 time=22ms TTL=113
Reply from 142.250.74.110: bytes=32 time=18ms TTL=113

Ping statistics for 142.250.74.110:
    Packets: Sent = 5, Received = 5, Lost = 0 (0% loss),
Approximate round trip times in milli-seconds:
    Minimum = 18ms, Maximum = 22ms, Average = 20ms

--------------------------------------

⚙️ Configuration Options

You can modify the following parameters in the source code or via configuration:

Timeout duration (default: 1000 ms)

Packet Size (default: 32 bytes)

Continuous Mode (true/false)

Logging Enabled (true/false)

-----------------------------------

🧩 Example Use Cases

Check if a remote server or website is reachable.

Measure network latency between your system and a host.

Diagnose connectivity issues in local or wide networks.

Automate ping tests for monitoring purposes.

--------------------------------------

📚 Future Enhancements

Support for async ping requests (multi-host).

Export results to CSV or JSON.

Integrate traceroute and DNS resolution features.

GUI interface (WPF / WinForms) for visual ping monitoring.
