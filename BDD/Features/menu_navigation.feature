Feature: Menu Navigation Feature
    As a site visitor
    I want to naviagate via menu items
    So that I can easily navigate to all pages

    Background:
      Given cookies are accepted   
    
      Scenario: Visitor can reach the Cabin Attendant page through the main menu
        Given I am on the job page of transavia
        When I navigate via the main menu to the Cabin page
        Then I have reached the cabin-attendant page