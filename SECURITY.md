# Security policy

Please report vulnerabilities privately through GitHub Security Advisories on this repository
("Report a vulnerability" in the Security tab). Do not open a public issue for them.

The plugin has no network access and starts only `/usr/sbin/ioreg`, `/usr/sbin/system_profiler`
and `/usr/bin/osascript` with fixed paths and argument lists, never through a shell.
