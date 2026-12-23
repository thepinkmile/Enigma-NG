Feature: Stand-in hardware REST API
	As the GUI app (and its automated tests)
	I want a mockable device/runtime API
	so the application can be built and tested before the physical hardware exists

@health
Scenario: The stand-in API reports healthy
	When I GET /health
	Then the response status is 200
	And the body reports mode "stand-in"

@hardware-status
Scenario: Hardware status reports the simulated machine
	When I GET /api/hardware/status
	Then the response status is 200
	And hardware is detected
	And the service is marked simulated

@telemetry
Scenario: Telemetry returns both INA219 sensors with spec-plausible values
	When I GET /api/telemetry
	Then the response status is 200
	And there are 2 readings
	And the rotor stack sensor reports address "0x45"
	And the power module sensor reports address "0x40"
	And every rotor stack current is within 0 to 3 amps

@system
Scenario: System stats returns gauge values in plausible ranges
	When I GET /api/system
	Then the response status is 200
	And the CPU temperature is between 15 and 100 degrees
	And the eFuse temperature is between 15 and 100 degrees
	And the CPU usage is between 0 and 100 percent
	And the RAM usage is positive and below the total

@encoder
Scenario: Encoder status reports a healthy CPLD
	When I GET /api/encoder
	Then the response status is 200
	And the CPLD is online
	And the encoded message count is non-negative
	And the last encode latency is between 0 and 100 milliseconds

@events
Scenario: The device event feed returns recent entries
	When I GET /api/events
	Then the response status is 200
	And the feed has at least 3 entries
	And every entry has a timestamp and a message

@configuration
Scenario: A valid machine configuration round-trips
	When I PUT a valid Enigma machine configuration
	And I GET /api/configuration
	Then the response status is 200
	And the stored configuration names the classic Enigma I pipeline

Scenario: An invalid configuration is rejected
	When I PUT the text "not a machine"
	Then the response status is 400
	And no configuration is stored

@programming
Scenario: Programming is stubbed in the stand-in
	When I GET /api/programming/status
	Then the response status is 200
	And programming is not active
	When I POST /api/programming/start for target "rotor-01"
	Then the response status is 200
	And programming is reported unsupported