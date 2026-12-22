# Security

Only the latest release receives security fixes.

To report a vulnerability, [open an issue](https://github.com/corderro-artz/akira/issues/new) that asks for a private contact. Do not include details of the vulnerability in the issue.

## Sensitive data in snapshots

A snapshot describes a machine in detail: user accounts, serial numbers, network configuration, running processes and the names of environment variables. Treat it as confidential. Environment variable values and process command lines, which often contain secrets, are included only if `MachineSnapshotOptions` asks for them.
