Feature: Menu Navigation Feature
    As a site visitor
    I want to naviagate via menu items
    So that I can easily navigate to all pages

    Background:
        Given cookies are accepted   
    
      @optional  
      Scenario: Navigate to cabin-attendant page
        Given I am on the job page of transavia
        When I click on menu item Fields
        And I click on menu item Cabin
        Then I have reached the cabin-attendant page