import path from 'path'
import chalk from 'chalk'
// import { dest, parallel, series, src } from 'gulp'
import pkg from 'gulp';
const { dest, parallel, series, src } = pkg;
import gulpSass from 'gulp-sass'
import * as dartSass from 'sass'
import autoprefixer from 'gulp-autoprefixer'
import cleanCSS from 'gulp-clean-css'
import rename from 'gulp-rename'
import consola from 'consola'


const __dirname = path.resolve()


// import { epOutput } from '@element-plus/build-utils'

const distFolder = path.resolve(__dirname, 'dist')
// const distBundle = path.resolve(epOutput, 'theme-chalk')

/**
 * compile theme-chalk scss & minify
 * not use sass.sync().on('error', sass.logError) to throw exception
 * @returns
 */
function buildThemeChalk() {
  const sass = gulpSass(dartSass)
  const noElPrefixFile = /(index|base|display)/
  return src(path.resolve(__dirname, 'src/*.scss'))
    .pipe(sass.sync())
    .pipe(autoprefixer({ cascade: false }))
    .pipe(
      cleanCSS({}, (details) => {
        consola.success(
          `${chalk.cyan(details.name)}: ${chalk.yellow(
            details.stats.originalSize / 1000
          )} KB -> ${chalk.green(details.stats.minifiedSize / 1000)} KB`
        )
      })
    )
    .pipe(
      rename((path) => {
        if (!noElPrefixFile.test(path.basename)) {
          path.basename = `c-${path.basename}`
        }
      })
    )
    .pipe(dest(distFolder))
}

/**
 * Build dark Css Vars
 * @returns
 */
function buildDarkCssVars() {
  const sass = gulpSass(dartSass)
  return src(path.resolve(__dirname, 'src/dark/index.scss'))
    .pipe(sass.sync())
    .pipe(autoprefixer({ cascade: false }))
    .pipe(
      cleanCSS({}, (details) => {
        consola.success(
          `${chalk.cyan(details.name)}: ${chalk.yellow(
            details.stats.originalSize / 1000
          )} KB -> ${chalk.green(details.stats.minifiedSize / 1000)} KB`
        )
      })
    )
    .pipe(dest(`${distFolder}/dark`))
}


// 拷贝element-plus样式文件到打包目录
// function copyElementPlusStyles() {
//   return src('node_modules/element-plus/theme-chalk/*')
//     .pipe(dest('dist/element-plus/theme-chalk'));
// }

// 监听文件变化  实时刷新浏览器
function watchFiles() {
  watch(path.resolve(__dirname, 'src/*.scss'), series(buildThemeChalk, browserSyncReload))
}
// 刷新浏览器
function browserSyncReload(cb) {
  browserSync.reload()
  cb()
}
// export const build = parallel(
//   copyThemeChalkSource,
//   series(buildThemeChalk, buildDarkCssVars, copyThemeChalkBundle)
// )
export const build = series(buildThemeChalk)

export default build
