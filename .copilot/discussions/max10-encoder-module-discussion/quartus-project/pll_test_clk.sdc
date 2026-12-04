create_clock -name clk10 -period 100.000 [get_ports clk10]
derive_pll_clocks
derive_clock_uncertainty