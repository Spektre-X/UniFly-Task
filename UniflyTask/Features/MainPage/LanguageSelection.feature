Feature: Language Selection

@smoke @language
Scenario: Switch through all available languages and verify server response, UI placeholder, and persistence
	Given I open the Unifly map application
	When I switch through each language and verify the server response and search placeholder:

		| Language   | LocaleCode | ExpectedPlaceholder      |
		| Deutsch    | de         | Adresse, Ort suchen...   |
		| Español    | es         | Buscar ubicaciones...    |
		| Nederlands | nl         | Zoek naar locaties...    |
		| English    | en         | Search for locations...  |
		| Français   | fr         | Recherche de lieux...    |

	Then the selected language "fr" with placeholder "Recherche de lieux..." should persist after reloading the page



	