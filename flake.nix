{
	inputs = {
		nixpkgs.url = "github:nixos/nixpkgs/nixos-unstable";
		flake-utils.url = "github:numtide/flake-utils";
		nixos-config.url = "github:MJorink/NixOS";
	};
	outputs = { self, nixpkgs, flake-utils, nixos-config }:
		flake-utils.lib.eachDefaultSystem (system:
			let
				pkgs = nixpkgs.legacyPackages.${system};
				myZsh = nixos-config.packages.${system}.myZsh;
			in {
				devShells.default = pkgs.mkShell {
					packages = [ pkgs.dotnet-sdk ];
					shellHook = ''
						exec ${myZsh}/bin/zsh
					'';
				};
			});
}
