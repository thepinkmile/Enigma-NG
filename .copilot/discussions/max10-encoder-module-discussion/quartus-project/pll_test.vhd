library ieee;
use ieee.std_logic_1164.all;
use ieee.numeric_std.all;

entity pll_test is
  port (
    clk10   : in  std_logic;                     -- 10 MHz in -> PIN_27
    rst_n   : in  std_logic;
    locked  : out std_logic;
    div_out : out std_logic_vector(4 downto 0)   -- keeps PLL outputs from being optimised away
  );
end entity;

architecture rtl of pll_test is
  component ATLPLL_ENC
    port (
      areset : in  std_logic;
      inclk0 : in  std_logic;
      c0, c1, c2, c3, c4 : out std_logic;
      locked : out std_logic
    );
  end component;

  signal c      : std_logic_vector(4 downto 0);
  signal areset : std_logic;
begin
  areset <= not rst_n;

  u_pll : ATLPLL_ENC
    port map (areset => areset, inclk0 => clk10,
              c0 => c(0), c1 => c(1), c2 => c(2), c3 => c(3), c4 => c(4),
              locked => locked);

  gen : for i in 0 to 4 generate
    signal cnt : unsigned(23 downto 0) := (others => '0');
  begin
    process (c(i)) begin
      if rising_edge(c(i)) then cnt <= cnt + 1; end if;
    end process;
    div_out(i) <= cnt(23);
  end generate;
end architecture;
