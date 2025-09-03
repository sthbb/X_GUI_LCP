import CustomWidget from "./customWidget";
import inputFileId from "./inputFileId";
import CStripGenerateModal from "./stripgeneratemodal";
import CStripHistModal from "./striphistmodal";
import CustomInputFile from "./customInputFile";
import CustomOutputFile from "./customOutputFile";
import RecipeParamCards from "./recipeParamCard";
import CBpmTraceModal from "./bpmTrace";
import CustomInputSelect from "./inputselect";

const widgets = {
  "custom-widget": CustomWidget,
  "c-input-fileid": inputFileId,
  "c-strip-generate-modal": CStripGenerateModal,
  "c-striphist-modal": CStripHistModal,
  "custom-input-file": CustomInputFile,
  "custom-outputRecipe-file": CustomOutputFile,
  "custom-recipe-card": RecipeParamCards,
  "c-bpm-trace-modal": CBpmTraceModal,
  "custom-input-select": CustomInputSelect,
};

export default widgets;
