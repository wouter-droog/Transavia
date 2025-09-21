Feature: Job Alert Feature
    As a site visitor
    I want to be able to configure job alerts
    So that I will be notified about job prospects

    Background:
      Given cookies are accepted

      Scenario: Visitor can configure a job alert from the Cabin Attendant job page
        Given I am on the cabin-attendant page
        When I open the Job Alert form
        And I fill out the Job Alert preferences:
          | field            | value                 |
          | email            | Test@TransaviaTest.nl |
          | locationContains | Schiphol              |
          | department       | IT                    |
          | language         | English               |
          | consent          | true                  |
        Then I can submit the Job Alert preferences