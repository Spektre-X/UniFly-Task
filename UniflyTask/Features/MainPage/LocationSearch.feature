Feature: Location Search

@search @smoke @regression
Scenario: Search by Location (Paris and Port of Antwerp)
	Given I open the Unifly map application
	When I search for "Paris" in the location search field
	And I select the search suggestion containing "PARIS - 0000034 (U_SPACE)"
	Then the selected location "PARIS - 0000034 (U_SPACE)" should be displayed in the UI
	And the map should center on exact API coordinates "48.8404, 2.4596" and UI coordinates "48° 50′ 25″ N 2° 27′ 35″ E"
	When I clear the selected location
	And I search for "Port of Antwerp" in the location search field
	And I select the search suggestion containing "PORT OF ANTWERP - 0000035 (U_SPACE)"
	Then the selected location "PORT OF ANTWERP - 0000035 (U_SPACE)" should be displayed in the UI
	And the map should center on exact API coordinates "51.3019, 4.3043" and UI coordinates "51° 18′ 07″ N 4° 18′ 15″ E"
