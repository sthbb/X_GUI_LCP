using System.Data;
using System.Runtime.Serialization;

namespace Nebula.Next.Utilities.PPCHelper
{
    [Serializable]
    public sealed class RecipeData : DataSet
    {
        private RecipeData(SerializationInfo info, StreamingContext context) : base(info, context)
        {
            //代码审查需要
        }

        /// <summary>
        /// Recipe Parsing DataSet
        /// </summary>
        public RecipeData()
        {
            // 0: ParaGroup Table
            CreateParameterGroupTable();
            // 1: Parameter Table
            CreateParameterTable();
            // 2: Point Ref Table
            CreatePlateAlignPointTable();
            // 3: Bond Point Table
            CreateBondPointTable();
            // 4: Wire Table
            CreateWireTable();
            // 5: PadToPad Table
            CreatePadToPad();
            // 6: Wire Compare Result Table
            CreateWireCompareTable();
            // 7: Para Compare Result Table
            CreateParaCompareTable();
            // 8: Off Parameter Table
            CreateOffParaTable();
            // 9: ASM ParaGroup Table
            CreateParameterGroupASMTable();
        }

        private void CreateWireCompareTable()
        {
            this.Tables.Add("WIRE_COMPARE");
            this.Tables["WIRE_COMPARE"]?.Columns.Add("WIREID", typeof(string));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("STARTPOINTATTRIBUTE", typeof(string));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("GOLDENSTARTPOINTX", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("CURRENTSTARTPOINTX", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("STARTPOINTXOVER", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("GOLDENSTARTPOINTY", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("CURRENTSTARTPOINTY", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("STARTPOINTYOVER", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("ENDPOINTATTRIBUTE", typeof(string));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("GOLDENENDPOINTX", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("CURRENTENDPOINTX", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("ENDPOINTXOVER", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("GOLDENENDPOINTY", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("CURRENTENDPOINTY", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("ENDPOINTYOVER", typeof(double));
            this.Tables["WIRE_COMPARE"]?.Columns.Add("ISPASS", typeof(string));
        }

        private void CreatePadToPad()
        {
            this.Tables.Add("START_TO_START");
            this.Tables["START_TO_START"]?.Columns.Add("BASE_START_ID", typeof(string));
            this.Tables["START_TO_START"]?.Columns.Add("BASE_START_X", typeof(double));
            this.Tables["START_TO_START"]?.Columns.Add("BASE_START_Y", typeof(double));
            this.Tables["START_TO_START"]?.Columns.Add("TARGET_START_ID", typeof(string));
            this.Tables["START_TO_START"]?.Columns.Add("TARGET_START_X", typeof(double));
            this.Tables["START_TO_START"]?.Columns.Add("TARGET_START_Y", typeof(double));
            this.Tables["START_TO_START"]?.Columns.Add("DISTANCE", typeof(double));
        }

        private void CreateParameterGroupTable()
        {
            this.Tables.Add("PARAMETER_GROUP");
            this.Tables["PARAMETER_GROUP"]?.Columns.Add("PARAMETER_GROUP_ID", typeof(string));
            this.Tables["PARAMETER_GROUP"]?.Columns.Add("PARAMETER_GROUP_NAME", typeof(string));
            this.Tables["PARAMETER_GROUP"]?.Columns.Add("DESCRIPTION", typeof(string));
        }

        private void CreateParameterGroupASMTable()
        {
            this.Tables.Add("PARAMETER_GROUP_ASM");
            this.Tables["PARAMETER_GROUP_ASM"]?.Columns.Add("PARAMETER_GROUP_ID", typeof(string));
            this.Tables["PARAMETER_GROUP_ASM"]?.Columns.Add("PARAMETER_GROUP_NAME", typeof(string));
            this.Tables["PARAMETER_GROUP_ASM"]?.Columns.Add("PARAMETER_TYPE", typeof(string));
        }

        private void CreateParameterTable()
        {
            this.Tables.Add("PARAMETER");
            this.Tables["PARAMETER"]?.Columns.Add("PARAMETER_ID", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("PARAMETER_GROUP_ID", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("PARAMETER_TYPE", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("PARAMETER_NAME", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("VALUE", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("MIN", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("MAX", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("UNITS", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("IS_PASS", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("LOWER", typeof(string));
            this.Tables["PARAMETER"]?.Columns.Add("UPPER", typeof(string));
        }

        private void CreatePlateAlignPointTable()
        {
            this.Tables.Add("PLATE_ALIGN_POINT");
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("DEVICE_ID", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("PLATE_ID", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("PLATE_NAME", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ATTRIBUTE", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("DESCRIPTION", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_X1", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_Y1", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_X2", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_Y2", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_X3", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_Y3", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_X4", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ALIGN_Y4", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("DEPEND_PLATE_ID", typeof(string));
            //this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MIDDLE_X", typeof(double))
            //this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MIDDLE_Y", typeof(double))

            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("INSTANCE_ID", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("INSTANCE_X", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("INSTANCE_Y", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("DEPEND_INSTANCE_ID", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ACCUMULATE_INSTANCE_X", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("ACCUMULATE_INSTANCE_Y", typeof(double));

            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("CENTER_X", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("CENTER_Y", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("CROSS_X", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("CROSS_Y", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("CROSS_FLAG", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MOVE_X", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MOVE_Y", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MOVE_X1", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MOVE_Y1", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MOVE_X2", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("MOVE_Y2", typeof(double));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("DEGREE", typeof(double));
            // DRAW COLOR
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("COLOR", typeof(string));
            this.Tables["PLATE_ALIGN_POINT"]?.Columns.Add("COLOR_POINT", typeof(string));
        }

        private void CreateBondPointTable()
        {
            this.Tables.Add("BOND_POINT");
            this.Tables["BOND_POINT"]?.Columns.Add("BOND_ID", typeof(string));
            this.Tables["BOND_POINT"]?.Columns.Add("PLATE_ID", typeof(string));
            this.Tables["BOND_POINT"]?.Columns.Add("X", typeof(double));
            this.Tables["BOND_POINT"]?.Columns.Add("Y", typeof(double));
        }

        private void CreateWireTable()
        {
            this.Tables.Add("WIRE");
            this.Tables["WIRE"]?.Columns.Add("WIRE_ID", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("START_PLATE_ID", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("START_ATTRIBUTE", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("START_BOND_ID", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("START_X", typeof(double));
            this.Tables["WIRE"]?.Columns.Add("START_Y", typeof(double));
            this.Tables["WIRE"]?.Columns.Add("END_PLATE_ID", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("END_ATTRIBUTE", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("END_BOND_ID", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("END_X", typeof(double));
            this.Tables["WIRE"]?.Columns.Add("END_Y", typeof(double));
            this.Tables["WIRE"]?.Columns.Add("PARAMETER_GROUP_ID", typeof(string));
            // COMPARE_COUNT
            this.Tables["WIRE"]?.Columns.Add("COMPARE_COUNT", typeof(int));
            //this.Tables["WIRE"]?.Columns["COMPARE_COUNT"]?.DefaultValue = -1
            // DRAW COLOR
            this.Tables["WIRE"]?.Columns.Add("COLOR", typeof(string));
            this.Tables["WIRE"]?.Columns.Add("COLOR_POINT", typeof(string));
        }

        private void CreateParaCompareTable()
        {
            this.Tables.Add("PARA_COMPARE");
            this.Tables["PARA_COMPARE"]?.Columns.Add("PARAMETERGROUPNAME", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("PARAMETERTYPE", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("PARAMETERNAME", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("PARAMETERUNITS", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("COMPAREMODE", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("LOWERLIMIT", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("UPPERLIMIT", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("SPECVALUE", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("CURRENTVALUE", typeof(string));
            this.Tables["PARA_COMPARE"]?.Columns.Add("ISPASS", typeof(string));
        }

        private void CreateOffParaTable()
        {
            this.Tables.Add("PARA_OFF");
            this.Tables["PARA_OFF"]?.Columns.Add("PARAMETERGROUPNAME", typeof(string));
            this.Tables["PARA_OFF"]?.Columns.Add("PARAMETERNAME", typeof(string));
            this.Tables["PARA_OFF"]?.Columns.Add("VALUE", typeof(string));
        }
    }
}
