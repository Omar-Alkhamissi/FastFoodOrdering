<template>
  <div class="text-center">
    <div class="text-h4 q-mt-md text-primary">Tray History</div>

    <div class="text-h6 text-negative q-mt-sm">{{ state.status }}</div>

    <!-- Table Headers -->
    <div class="q-mt-lg q-mx-md">
      <div
        class="row text-weight-bold text-primary q-pa-sm"
        style="background-color: #f8f9fa; border-bottom: 2px solid #dee2e6"
      >
        <div class="col-2 text-center">ID</div>
        <div class="col-6 text-center">Date Created</div>
        <div class="col-4 text-center">Total Cals.</div>
      </div>
    </div>

    <!-- Table Body -->
    <div class="q-mx-md" style="border: 1px solid #dee2e6; border-top: none">
      <div
        v-for="(tray, index) in state.trays"
        :key="tray.id"
        class="row items-center cursor-pointer q-pa-sm"
        :style="[
          'border-bottom: 1px solid #dee2e6;',
          index % 2 === 0 ? 'background-color: #ffffff;' : 'background-color: #f8f9fa;',
        ]"
        @click="selectTray(tray.id)"
      >
        <div class="col-2 text-center">{{ tray.id }}</div>
        <div class="col-6 text-center">{{ formatDate(tray.dateCreated) }}</div>
        <div class="col-4 text-center">{{ tray.totalCalories }}</div>
      </div>
    </div>

    <!-- Tray Details Dialog -->
    <q-dialog v-model="state.traySelected" transition-show="rotate" transition-hide="rotate">
      <q-card style="min-width: 350px">
        <q-card-actions align="right">
          <q-btn flat label="X" color="primary" v-close-popup class="text-h5" />
        </q-card-actions>

        <q-card-section class="text-center">
          <div class="text-h5 text-primary text-weight-bold">Tray #{{ state.selectedTrayId }}</div>
          <div class="text-body2 q-mt-xs">
            {{ state.selectedTrayDate }}
          </div>
        </q-card-section>

        <q-card-section class="text-center">
          <q-avatar size="60px" square>
            <img src="img/tray.png" />
          </q-avatar>
        </q-card-section>

        <!-- Table Headers -->
        <q-card-section class="q-pa-none">
          <div class="row q-pa-md" style="background-color: #f5f5f5">
            <div class="col-3 text-primary text-weight-bold">Qty</div>
            <div class="col-9 text-primary text-weight-bold">Menu Item</div>
          </div>
        </q-card-section>

        <!-- Tray Items Table -->
        <q-card-section class="q-pa-none">
          <q-scroll-area style="height: 200px">
            <div v-for="(item, index) in state.trayDetails" :key="item.menuItemId">
              <div
                class="row q-pa-md items-center"
                :style="index % 2 === 0 ? 'background-color: #fafafa;' : 'background-color: white;'"
              >
                <div class="col-3">{{ item.qty }}</div>
                <div class="col-9">{{ item.description }}</div>
              </div>
            </div>
          </q-scroll-area>
        </q-card-section>

        <!-- Nutritional Totals Chip -->
        <q-card-section class="text-center">
          <q-chip icon="bookmark" color="primary" text-color="white">
            Nutritional Totals
            <q-tooltip transition-show="flip-right" transition-hide="flip-left" text-color="white">
              <table
                style="
                  border-collapse: collapse;
                  width: 100%;
                  color: white;
                  border: 3px solid white;
                "
              >
                <tbody>
                  <tr>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Protein {{ state.trayTotals.totalProtein }} gm
                    </td>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Calories {{ state.trayTotals.totalCalories }}
                    </td>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Carbs {{ state.trayTotals.totalCarbs }}
                    </td>
                  </tr>
                  <tr>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Fibre {{ state.trayTotals.totalFibre }} gm
                    </td>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Choles. {{ state.trayTotals.totalCholesterol }} mg
                    </td>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Salt {{ state.trayTotals.totalSalt }} mg
                    </td>
                  </tr>
                  <tr>
                    <td style="padding: 8px; font-weight: bold; width: 33%">
                      Fat {{ state.trayTotals.totalFat }} gm
                    </td>
                    <td style="padding: 8px; width: 33%"></td>
                    <td style="padding: 8px; width: 33%"></td>
                  </tr>
                </tbody>
              </table>
            </q-tooltip>
          </q-chip>
        </q-card-section>
      </q-card>
    </q-dialog>
  </div>
</template>

<script>
import { reactive, onMounted } from 'vue'
import { fetcher } from 'src/utils/apiutil.js'
import { formatDate } from 'src/utils/formatutil.js'

export default {
  setup() {
    const state = reactive({
      status: '',
      trays: [],
      traySelected: false,
      selectedTrayId: 0,
      selectedTrayDate: '',
      trayDetails: [],
      trayTotals: {
        totalCalories: 0,
        totalCarbs: 0,
        totalCholesterol: 0,
        totalFat: 0,
        totalFibre: 0,
        totalProtein: 0,
        totalSalt: 0,
      },
    })

    const loadTrays = async () => {
      state.status = 'Loading trays...'
      try {
        const user = JSON.parse(sessionStorage.getItem('user'))
        const data = await fetcher(`tray/${user.email}`)
        if (data.error) {
          state.status = data.error
        } else {
          state.trays = data
          state.status = `loaded ${state.trays.length} trays`
        }
      } catch (err) {
        console.error(err)
        state.status = `Error: ${err.message}`
      }
    }

    const selectTray = async (trayId) => {
      state.selectedTrayId = trayId
      state.status = 'Loading tray details...'
      try {
        const user = JSON.parse(sessionStorage.getItem('user'))
        const payload = await fetcher(`tray/${trayId}/${user.email}`)
        if (payload.error) {
          state.status = payload.error
        } else {
          state.trayDetails = payload
          if (payload.length > 0) {
            // Get totals from first item (all items have same totals for the tray)
            const firstItem = payload[0]
            state.trayTotals = {
              totalCalories: firstItem.totalCalories,
              totalCarbs: firstItem.totalCarbs,
              totalCholesterol: firstItem.totalCholesterol,
              totalFat: firstItem.totalFat,
              totalFibre: firstItem.totalFibre,
              totalProtein: firstItem.totalProtein,
              totalSalt: firstItem.totalSalt,
            }
            state.selectedTrayDate = firstItem.dateCreated
          }
          state.traySelected = true
          state.status = `loaded ${state.trays.length} trays`
        }
      } catch (err) {
        console.error(err)
        state.status = `Error: ${err.message}`
      }
    }

    onMounted(loadTrays)

    return {
      state,
      selectTray,
      formatDate,
    }
  },
}
</script>
