import path from 'path'
import cssWrap from 'gulp-css-wrap';
import pkg from 'gulp';
import rename from 'gulp-rename'
import cleanCSS from 'gulp-clean-css'
import gulpReplace from 'gulp-replace'
const __dirname = path.resolve()
const { dest, series, src } = pkg;
const distFolder = path.resolve(__dirname, 'es')

function buildCssWrap(){
    return src(path.resolve(__dirname, 'es/style.css'))
    .pipe(cssWrap({ selector: ".x-designer" }))
    .pipe(rename((path) => path.basename = `wrap-${path.basename}`))
    .pipe(gulpReplace(/:root/g, ""))
    .pipe(cleanCSS())
    .pipe(dest(distFolder))
}
export const build = series(buildCssWrap)

export default build
