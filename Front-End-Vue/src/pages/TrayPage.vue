<template>
  <div class="text-center">
    <div class="text-h4 q-mt-md text-primary">Tray Contents</div>

    <q-avatar class="q-mt-md" size="xl" square>
      <img src="img/tray.png" />
    </q-avatar>

    <div class="text-h6 text-positive q-mt-sm">{{ state.status }}</div>

    <!-- Headings -->
    <q-item class="q-mt-lg">
      <q-item-section class="col-2 text-h6 text-primary">QTY</q-item-section>
      <q-item-section class="text-h6 text-primary text-left">DESCRIPTION</q-item-section>
    </q-item>

    <q-scroll-area style="height: 45vh">
      <q-card class="q-ma-md" v-for="trayItem in state.tray" :key="trayItem.id">
        <q-list separator>
          <q-item clickable>
            <q-item-section class="col-2">{{ trayItem.qty }}</q-item-section>
            <q-item-section class="text-left">
              {{ trayItem.item.description }}
            </q-item-section>
          </q-item>
        </q-list>
      </q-card>
    </q-scroll-area>

    <!-- Totals Chip -->
    <div class="q-mt-md">
      <q-chip icon="bookmark" color="primary" text-color="white">
        Totals
        <q-tooltip transition-show="flip-right" transition-hide="flip-left" text-color="white">
          <table
            style="border-collapse: collapse; width: 100%; color: white; border: 3px solid white"
          >
            <tbody>
              <tr>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Protein {{ state.protTot }} gm
                </td>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Calories {{ state.calTot }}
                </td>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Carbs {{ state.carbTot }}
                </td>
              </tr>
              <tr>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Fibre {{ state.fbrTot }} gm
                </td>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Choles. {{ state.cholTot }} mg
                </td>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Salt {{ state.saltTot }} mg
                </td>
              </tr>
              <tr>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Fat {{ state.fatTot }} gm
                </td>
                <td style="padding: 8px; font-weight: bold; width: 33%">
                  Sugar {{ state.sugTot }} gm
                </td>
                <td style="padding: 8px; width: 33%"></td>
              </tr>
            </tbody>
          </table>
        </q-tooltip>
      </q-chip>
    </div>

    <!-- Save and Clear Tray Buttons -->
    <div class="q-mt-lg">
      <q-btn
        class="q-mr-sm"
        color="primary"
        label="Save Tray"
        :disable="state.tray.length < 1"
        @click="saveTray()"
      />
      <q-btn color="negative" label="Clear Tray" @click="clearTray" />
    </div>
  </div>
</template>

<script>
import { reactive, onMounted } from 'vue'
import { poster } from 'src/utils/apiutil.js'

export default {
  setup() {
    const state = reactive({
      status: '',
      tray: [],
      protTot: 0,
      calTot: 0,
      carbTot: 0,
      fbrTot: 0,
      cholTot: 0,
      saltTot: 0,
      fatTot: 0,
      sugTot: 0,
    })

    onMounted(() => {
      // load
      state.tray = JSON.parse(sessionStorage.getItem('tray') || '[]')
      state.status = `Loaded ${state.tray.length} items`

      // calculate totals
      state.tray.forEach(({ qty, item }) => {
        state.protTot += item.protein * qty
        state.calTot += item.calories * qty
        state.carbTot += item.carbs * qty
        state.fbrTot += item.fibre * qty
        state.cholTot += item.cholesterol * qty
        state.saltTot += item.salt * qty
        state.fatTot += item.fat * qty
        state.sugTot += item.sugar * qty
      })
    })

    const saveTray = async () => {
      let user = JSON.parse(sessionStorage.getItem('user'))
      let tray = JSON.parse(sessionStorage.getItem('tray'))
      try {
        state.status = 'sending tray info to server'
        let trayHelper = { email: user.email, selections: tray }
        let payload = await poster('tray', trayHelper)
        if (payload.indexOf('not') > 0) {
          state.status = payload
        } else {
          clearTray()
          state.status = payload
        }
      } catch (err) {
        console.log(err)
        state.status = `Error add tray: ${err}`
      }
    }

    const clearTray = () => {
      sessionStorage.removeItem('tray')
      state.tray = []
      state.status = 'Tray cleared'
      state.protTot =
        state.calTot =
        state.carbTot =
        state.fbrTot =
        state.cholTot =
        state.saltTot =
        state.fatTot =
        state.sugTot =
          0
    }

    return {
      state,
      clearTray,
      saveTray,
    }
  },
}
</script>
