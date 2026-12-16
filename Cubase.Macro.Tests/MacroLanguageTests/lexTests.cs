namespace Cubase.Macro.Tests.MacroLanguageTests
{
    [TestClass]
    public class lexTests : BaseMidiTest
    {

        private static bool UseFakes = true;

        public lexTests() : base(UseFakes)
        {
        }

        [TestMethod]
        public void Test_Script_Import()
        {
            this.cLService.RunScriptFromFileName("C:\\deleteme\\scripts\\script1.nln", (err) => { }, (prog) => { });
        }

        [TestMethod]
        public void Test_Functions()
        {
            this.StartMidiService();
            string script = """
                [Description("Record with either punch in or punch in/out. ")]
                [Name("Record")]
                [Parameter("Punch In", true)]
                [Parameter("Punch Out", false)]
                var punchIn = GetParameter("Punch In")
                var punchOut = GetParameter("Punch Out") 

                if (punchIn == true) and (punchOut == false) then 
                   var setLocatorResult = ExecuteMidi("Set Left Locator")
                end if
                
                """;

            this.cLService.RunScript(script, (error) =>
            {
                Console.WriteLine(error);
            }, (p) => { });
        }

        [TestMethod]
        public void Test_Get_And_Set_Locations()
        {
            this.StartMidiService();
            string script = """
                var currentLocation = GetTransportLocation()
                var midiResult = ExecuteMidi("Go to Right Locator Position")
                var rightLocatorPosition = GetTransportLocation()
                var resetPosition = SetTransportLocation(currentLocation) 
                """;
            this.cLService.RunScript(script, (error) =>
            {
                Console.WriteLine(error);
            }, (p) => { });

        }

        [TestMethod]
        public void Test_Punch_In_Out()
        {
            this.StartMidiService();

            string script = """
                [Description("Records From Punch In To Punch Out")]
                [Name("Record Punch In-Out")]
                // show tracks that have data AND selected tracks
                var showSelectedAndDataResult = ExecuteMidi("ShowAllTracksWithDataAndSelected")
                if (showSelectedAndDataResult == true) then
                     var gotoRightLocatorResult = ExecuteMidi("Go to Right Locator Position")
                     if (gotoRightLocatorResult == true) then
                           var targetLocation = GetTransportLocationAsNumber()   
                     end if
                     // go to left locator
                     var setLocatorResult = ExecuteMidi("Go to Left Locator Position")
                     if (setLocatorResult == true) then
                         var punchInResult = ExecuteMidi("Punch IN")
                         if (punchinResult == true) then
                               var punchOutResult = ExecuteMidi("Punch Out")
                               if (punchOutResult == true) then
                                  var setToRecord = SetSelected("Record",true)
                                  if (setToRecord == true) then 
                                     // go back 4 bars as a leadin
                                      var moveCursorBack = ExecuteMidi("Cursor Back 1 Bar", 4)
                                      if (moveCursorBack == true) then
                                          SetTransport("Play", true) 
                                          var currentLocation = targetLocation
                                          while (currentLocation < targetLocation)
                                              Wait(200)
                                              currentLocation = GetTransportLocationAsNumber()
                                          end while 
                                          ExecuteMidi("Stop")
                                          var hasStopped = GetTransport("Play")
                                          if (hasStopped == true) then 
                                                SetTransport("PunchIn", false)
                                                SetTransport("PunchOut", false)
                                                ExecuteMidi("Go to Left Locator Position")
                                          end if
                                      end if    
                                  end if
                              end if                    
                         end if 
                     end if    
                end if

                
                """;
            this.cLService.RunScript(script, (error) =>
            {
                Console.WriteLine(error);
            }, (p) => { });
        }

        [TestMethod]
        public void ExecuteMacro()
        {
            this.StartMidiService();

            string script = """
                var result = SelectEnableByName("Groove Agent")
                if result == true then
                   // RecordDisableByName("Groove Agent")
                   // ExecuteMidi("Start")
                end if  
                """;
            this.cLService.RunScript(script, (error) =>
            {
                Console.WriteLine(error);
            }, (p) => { });
        }

        [TestMethod]
        public void Test_Parameters()
        {
            string script = """
                var variable = "asdasdasd"
                SetParameter("knobby", 200.06)
                SetParameter(variable)
                var textvar1 = GetParameter("knobby")
                var textvar2 = GetParameter("variable")
                """;
            this.cLService.RunScript(script, (err) =>
            {
                Console.WriteLine(err);
            }, (progress) => { });
        }

        [TestMethod]
        public void Test_Numeric_Compare()
        {
            string script = """
                var num1 = 100
                var num2 = 200

                if (num2 > num1) then 
                end if
  
                """;
            this.cLService.RunScript(script, (err) =>
            {
                Console.WriteLine(err);
            }, (progress) => { });
        }

        [TestMethod]
        public void Test_While()
        {

            this.StartMidiService();
            string script = """
                var location = GetTransportLocation()
                var startPlay = SetTransport("Play", true)
                if (startPlay == true) then 
                   var newLocation = location
                   while (newLocation == location) 
                      Wait(10) // wait 10 milliseconds 
                      newLocation = GetTransportLocation()
                   end while
                   var stopPlay = SetTransport("Stop", true)
                end if     
                """;
            this.cLService.RunScript(script, (err) =>
            {
                Console.WriteLine(err);
            }, (progress) => { });
        }

        [TestMethod]
        public void Test_SetSelected()
        {
            this.StartMidiService();
            string script = """
                // set left locator to cursor position 
                var setLocatorResult = ExecuteMidi("Set Left Locator")
                if (setLocatorResult == true) then 
                   // move back 4 bars 
                   var moveCursorBack = ExecuteMidi("Cursor Back 1 Bar", 4)
                   if (moveCursorBack == true) then
                      // set marker 3 to current position 
                      var setMarker3 = ExecuteMidi("Set Marker 3")
                      if (setMarker3 == true) then 
                        // set any selected tracks into record mode 
                        var result = SetSelected("Record",true)
                        if (result == true) then 
                           // enable punch in 
                           var enablePunchIn = SetTransport("PunchIn", true)
                           if (enablePunchIn == true) then
                              var enablePlay = SetTransport("Play", true) 
                           end if   
                        end if
                      end if
                   end if                      
                end if
                """;
            var tskj = Task.Run(() =>
            {
                var tlist = this.midiService.TrackCollection.GetSelectedTracks();
                while (tlist.Count == 0)
                {
                    Thread.Sleep(1000);
                    tlist = this.midiService.TrackCollection.GetSelectedTracks();
                }
            });
            tskj.Wait();
            this.cLService.RunScript(script, (error) =>
            {
                Console.WriteLine(error);
            }, (progress) => { });
        }

        [TestCleanup]
        public void TearDown()
        {
            this.midiService.Dispose();
        }

        private void StartMidiService()
        {
            var task = Task.Run(() =>
            {
                this.midiService.Initialise();
                while (!this.midiService.Initialised)
                {
                    Thread.Sleep(500);
                }
                while (this.midiService.TrackCollection.Count == 0)
                {
                    Thread.Sleep(1000);
                }
            });
            task.Wait();
        }
    }
}
